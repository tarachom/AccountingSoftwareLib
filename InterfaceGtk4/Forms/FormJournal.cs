/*
Copyright (C) 2019-2026 TARAKHOMYN YURIY IVANOVYCH
All rights reserved.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

/*
Автор:    Тарахомин Юрій Іванович
Адреса:   Україна, м. Львів
Сайт:     accounting.org.ua
*/

using Gtk;
using Gdk;
using AccountingSoftware;

namespace InterfaceGtk4;

/// <summary>
/// Основа для класів:
///     DocumentFormJournalBase (ДокументФормаЖурналБазовий),
///     DirectoryFormJournalBase (ДовідникФормаЖурналБазовий),
///     RegisterAccumulationFormJournalBase (РегістриНакопиченняФормаЖурналБазовий)
///     RegisterAccumulationFormJournalSmall (РегістриНакопиченняФормаЖурналБазовий)
///     RegisterInformationFormJournalBase (РегістриІнформаціїФормаЖурналБазовий)
/// </summary>
[GObject.Subclass<Form>]
public abstract partial class FormJournal : Form
{
    /// <summary>
    /// Вспливаюче вікно власник даної форми (у випадку якщо форма поміщена у Popover)
    /// </summary>
    public Popover? PopoverParent { get; set; } = null;

    /// <summary>
    /// Елемент на який треба спозиціонувати список при обновленні
    /// </summary>
    public UniqueID? SelectPointerItem { get; set; } = null;

    /// <summary>
    /// Табличний список
    /// </summary>
    public ColumnView Grid { get; } = ColumnView.NewWithProperties([]);

    /// <summary>
    /// Дані для табличного списку
    /// </summary>
    public virtual Gio.ListStore Store { get; } = Gio.ListStore.NewWithProperties([]);

    /// <summary>
    /// Відбори
    /// </summary>
    public List<Where>? WhereList { get; set; } = null;

    /// <summary>
    /// Прокрутка дерева
    /// </summary>
    protected ScrolledWindow ScrollGrid { get; } = ScrolledWindow.New();

    /// <summary>
    /// Прокрутка для сторінок
    /// </summary>
    protected ScrolledWindow ScrollPages { get; } = ScrolledWindow.New();

    /// <summary>
    /// Бокс для сторінок
    /// </summary>
    protected Box HBoxPages { get; } = New(Orientation.Horizontal, 0);

    /// <summary>
    /// Інформування про стан відборів
    /// </summary>
    protected Label TypeWhereStateInfo { get; } = Label.New(null);

    /// <summary>
    /// Режим який вказує що форма використовується як елемент в іншій формі 
    /// (наприклад дерево використовується в ішому журналі)
    /// </summary>
    public bool CompositeMode { get; set; } = false;

    partial void Initialize()
    {
        //Не переміщати стовпчики
        Grid.Reorderable = false;

        ScrollGrid.SetPolicy(PolicyType.Automatic, PolicyType.Automatic);

        //Для Popover - дозволяємо поповеру розширюватися до природного розміру вмісту, якщо є місце
        //ScrollGrid.PropagateNaturalHeight = true;
        ScrollGrid.PropagateNaturalWidth = true;
        ScrollGrid.MaxContentHeight = 500; //Максимальна межа

        ScrollPages.SetPolicy(PolicyType.Automatic, PolicyType.Never);

        EventControllerKey contrKey = EventControllerKey.New();
        Grid.AddController(contrKey);
        contrKey.OnKeyReleased += async (sender, args) =>
        {
            //Оновлення сторінки
            if (args.Keyval == Gdk.Constants.KEY_F5)
                await Refresh();
        };

        //Оновлення даних в таблиці
        OnEnqueueRecordsChangedQueue += async (_, _) => await UpdateRecords();

        //Відображення поточного стану відборів (пошук, фільт і т.д)
        OnTypeWhereStateChanged += (_, args) => TypeWhereStateChanged(args);
    }

    #region Function

    /// <summary>
    /// Перед початком завантаження даних в Store (на початку LoadRecords)
    /// </summary>
    public virtual void BeforeLoadRecords()
    {
        if (PopoverParent == null)
            NotebookFunc?.SpinnerOn(GetName());
    }

    /// <summary>
    /// Для таблиці. Функція викликається після завантаження даних в Store (в кінці LoadRecords)
    /// </summary>
    /// <param name="selectPosition">Позиція елемента який треба виділити</param>
    public virtual void AfterLoadRecords(uint selectPosition = 0)
    {
        if (PopoverParent == null)
            NotebookFunc?.SpinnerOff(GetName());

        PagesShow();

        //Позиціювання на останньому елементі вибірки у випадку Pages.StartingPosition.End
        if (selectPosition == 0 && Store.GetNItems() > 0 && SelectPointerItem == null &&
            PageStartingPosition == Pages.StartingPosition.End && PagesSettings.CurrentPage == PagesSettings.Record.Pages)
            selectPosition = Store.GetNItems();

        //Виділення рядка
        if (selectPosition > 0)
        {
            Grid.Model.SelectItem(selectPosition - 1, false);

            //Функція яка викликається після повного завантаження
            GLib.Functions.IdleAdd(GLib.Constants.PRIORITY_LOW, () =>
            {
                ScrollTo(selectPosition);
                return false;
            });
        }
    }

    /// <summary>
    /// Для дерева. Саме тіло функції реалізується у класі який відповідає за дерево (наприклад клас DirectoryFormJournalBaseTree)
    /// Функція викликається після завантаження даних в Store (в кінці LoadRecords) і передає UniqueID
    /// </summary>
    /// <param name="parents">Колекція родичів</param>
    /// <param name="select">UniqueID елемента який треба виділити</param>
    /// <returns></returns>
    public virtual async Task AfterLoadRecords(List<UniqueID> parents, UniqueID? select = null) => await Task.CompletedTask;

    /// <summary>
    /// Прокрутка
    /// </summary>
    /// <param name="selectPosition"></param>
    protected virtual void ScrollTo(uint selectPosition)
    {
        uint rowCount = Store.GetNItems();
        if (rowCount > 0 && Grid.Vadjustment != null)
        {
            //Видима частина
            double pageSize = Grid.Vadjustment.PageSize;

            //Максимальне значення
            double upper = Math.Round(Grid.Vadjustment.Upper);

            if (pageSize > 0 && upper > 0 && upper > pageSize)
            {
                //Висота одного рядка
                double rowHeidth = upper / rowCount;

                //Висота для потрібної позиції
                double value = rowHeidth * selectPosition;

                //Розмір половини видимої частини
                double pageSizePart = pageSize / 2;

                if (value > pageSizePart)
                    Grid.Vadjustment.SetValue(value - pageSizePart);
            }
        }
    }

    /// <summary>
    /// При виділенні елементів в таблиці
    /// </summary>
    protected virtual void GridOnSelectionChanged(SelectionModel sender, SelectionModel.SelectionChangedSignalArgs args)
    {
        Bitset selection = Grid.Model.GetSelection();

        //Коли виділений один рядок
        if (selection.GetMinimum() == selection.GetMaximum())
        {
            uint position = selection.GetMaximum();
            if (Store.GetObject(position) is IRowSubclassJournal row)
                SelectPointerItem = row.UniqueID;
        }
    }

    /// <summary>
    /// Функція повертає список вибраних елементів
    /// </summary>
    /// <returns>Список вибраних елементів якщо є вибрані, або пустий список</returns>
    public virtual List<IRowSubclassJournal> GetSelection()
    {
        List<IRowSubclassJournal> rows = [];

        MultiSelection model = (MultiSelection)Grid.Model;
        Bitset selection = model.GetSelection();

        for (uint i = selection.GetMinimum(); i <= selection.GetMaximum(); i++)
            if (model.IsSelected(i) && model.GetObject(i) is IRowSubclassJournal row)
                rows.Add(row);

        return rows;
    }

    /// <summary>
    /// Функція повертає ІД виділених рядків які бере з функції GetSelection()
    /// </summary>
    /// <returns>Масив ІД виділених рядків. Без пустих UnigueID</returns>
    public UniqueID[] GetSelectionUnigueID() =>
        [.. GetSelection().Where(x => !x.UniqueID.IsEmpty()).Select(x => x.UniqueID)];

    /// <summary>
    /// Відкриває Popover із списком лінків. Використовується для меню
    /// </summary>
    /// <param name="widget">Прикріплення Popover</param>
    /// <param name="links">Масив лінків</param>
    public void CreatePopoverMenu(Widget widget, NameValue<Action<UniqueID[]>>[]? links)
    {
        if (links != null)
        {
            Popover popover = Popover.New();
            popover.SetParent(widget);
            popover.Position = PositionType.Bottom;

            ListBox list = ListBox.New();
            list.SelectionMode = SelectionMode.None;
            list.Hexpand = true;

            popover.SetChild(list);

            foreach (var item in links)
            {
                ListBoxRow row = ListBoxRow.New();
                Box hBox = New(Orientation.Horizontal, 0);

                //Картинка на початку елемента меню
                Image image = Image.NewFromPaintable(Icon.ForTabularLists.Normal);
                image.MarginStart = 5;
                hBox.Append(image);

                //Лінк
                LinkButton link = LinkButton.New("");
                link.Label = item.Name;
                link.TooltipText = link.Label;
                link.Halign = Align.Start;
                link.Hexpand = true;
                link.OnActivateLink += (_, _) =>
                {
                    item.Value?.Invoke(GetSelectionUnigueID());
                    return true;
                };
                hBox.Append(link);

                row.SetChild(hBox);
                list.Append(row);
            }

            popover.Show();
        }
    }

    /// <summary>
    /// Оновлення таблиці і скидання всіх відборів
    /// </summary>
    protected async Task Refresh()
    {
        TypeWhereState = TypeWhere.Standart;
        WhereList = null;

        PagesClear();
        await LoadRecords();
    }

    #endregion

    #region UpdateRecords

    /// <summary>
    /// Черга для змінених об'єктів. Сюди поміщаються списки порцій List<ObjectChanged> змінених об'єктів
    /// </summary>
    public Queue<List<ObjectChanged>> RecordsChangedQueue { get; } = [];

    /// <summary>
    /// Блокування черги
    /// </summary>
    public readonly Lock Loсked = new();

    /// <summary>
    /// Подія яка виникає після поміщення змінених об'єктів у чергу
    /// </summary>
    protected event EventHandler? OnEnqueueRecordsChangedQueue;

    /// <summary>
    /// Привязка функції для відслідковування зміни об'єктів
    /// </summary>
    protected virtual void RunUpdateRecords()
    {
        string codePage = PopoverParent != null ? Guid.NewGuid().ToString() : GetName();

        //При закритті PopoverParent
        PopoverParent?.OnHide += (_, _) =>
        {
            NotebookFunc?.RemoveChangeFunc(codePage);
            //GC.Collect();
        };

        NotebookFunc?.AddChangeFunc(codePage, records => //Записи які були змінені
        {
            if (records.Count == 0) return;

            //Групування записів за типом
            List<ObjectChanged> filtered = [];
            List<Guid> deleted = [];
            Dictionary<Guid, ObjectChanged> updated = [];

            foreach (var record in records)
            {
                switch (record.Type)
                {
                    case TypeObjectChanged.Add:
                        filtered.Add(record);
                        break;
                    case TypeObjectChanged.Delete:
                        deleted.Add(record.Uid);
                        break;
                    case TypeObjectChanged.Update:
                        updated[record.Uid] = record;
                        break;
                }
            }

            //Видалення записів із Store які були видалені в базі
            /*if (deleted.Count > 0)//!!! глюк в д
            {
                MultiSelection model = (MultiSelection)Grid.Model;
                for (int i = (int)model.GetNItems() - 1; i >= 0; i--)
                {
                    var o = model.GetObject((uint)i);
                    if (o switch { TreeListRow x => x.GetItem(), _ => o } is IRowSubclassJournal row && deleted.Contains(row.UniqueID.UGuid))
                    {
                        Store.Remove((uint)i);
                        deleted.Remove(row.UniqueID.UGuid);
                    }
                }
            }*/

            if (deleted.Count > 0)
            {
                for (int i = (int)Store.GetNItems() - 1; i >= 0; i--)
                {
                    var o = Store.GetObject((uint)i);
                    if (o is IRowSubclassJournal row && deleted.Contains(row.UniqueID.UGuid))
                    {
                        Store.Remove((uint)i);
                        deleted.Remove(row.UniqueID.UGuid);
                    }
                }
            }

            //Перевірка чи присутні в таблиці записи які були змінені
            if (updated.Count > 0)
            {
                MultiSelection model = (MultiSelection)Grid.Model;
                for (uint i = 0; i < model.GetNItems(); i++)
                {
                    var o = model.GetObject(i);
                    if (o switch { TreeListRow x => x.GetItem(), _ => o } is IRowSubclassJournal row && updated.TryGetValue(row.UniqueID.UGuid, out var obj))
                    {
                        filtered.Add(obj);
                        updated.Remove(row.UniqueID.UGuid);
                    }
                }
            }

            if (filtered.Count > 0)
            {
                //Добавлення в чергу
                lock (Loсked)
                {
                    RecordsChangedQueue.Enqueue(filtered);
                }

                OnEnqueueRecordsChangedQueue?.Invoke(null, EventArgs.Empty);
            }
        },
        //Відбір по типу як задано в конфігураторі Довідники.<Назва> або Документи.<Назва>
        TypeName);
    }

    #endregion

    #region Virtual & Abstract Function

    protected virtual void GridModel() { }

    /// <summary>
    /// Присвоєння значень
    /// </summary>
    public virtual Task SetValue() => Task.CompletedTask;

    /// <summary>
    /// Додаткова функція яка викликається із SetValue
    /// </summary>
    protected virtual Task BeforeSetValue() => Task.CompletedTask;

    /// <summary>
    /// Фокус за стандартом
    /// </summary>
    public virtual void DefaultGrabFocus() => Grid.GrabFocus();

    /// <summary>
    /// Завантаження списку
    /// </summary>
    public virtual Task LoadRecords() => Task.CompletedTask;

    /// <summary>
    /// Довантаження даних в дерево
    /// </summary>
    /// <param name="parent">Вітка родич</param>
    public virtual Task<List<DirectoryHierarchicalRow>> LoadChildren(UniqueID[] parents) => Task.FromResult(new List<DirectoryHierarchicalRow>());

    /// <summary>
    /// Пустий рядок
    /// </summary>
    public virtual DirectoryHierarchicalRow LoadEmptyChildren() => DirectoryHierarchicalRow.New();

    /// <summary>
    /// Оновлення списку
    /// </summary>
    public virtual Task UpdateRecords() => Task.CompletedTask;

    /// <summary>
    /// Відображення стану відборів у Label TypeWhereStateInfo
    /// </summary>
    protected virtual void TypeWhereStateChanged(TypeWhere typeWhereState)
    {
        TypeWhereStateInfo.SetText(typeWhereState switch
        {
            TypeWhere.Standart => "Звичайний",
            TypeWhere.Filter => "Застосовано фільтр",
            TypeWhere.Search => "Застосовано пошук",
            _ => ""
        });
    }

    #endregion

    #region Pages

    /// <summary>
    /// Налаштування для обчислення і виводу сторінок
    /// </summary>
    Pages.Settings PagesSettings { get; } = new();

    /// <summary>
    /// Розмір сторінки
    /// </summary>
    public int PageSize
    {
        get => PagesSettings.PageSize;
        set => PagesSettings.PageSize = value;
    }

    /// <summary>
    /// Початкове позиціювання (на початок чи кінець)
    /// </summary>
    public Pages.StartingPosition PageStartingPosition
    {
        get => PagesSettings.Position;
        set => PagesSettings.Position = value;
    }

    /// <summary>
    /// Скидає розрахунки сторінок
    /// </summary>
    protected void PagesClear() => PagesSettings.Clear();

    /// <summary>
    /// Показувати нумерацію, якщо сторінка єдина
    /// </summary>
    public bool ShowOnSinglePage { get; set; } = false;

    /// <summary>
    /// Задає параметри сторінок
    /// </summary>
    /// <param name="size">Розмір сторінки</param>
    /// <param name="position">Позиціювання вибірки на початку</param>
    public void SetPagesSettings(int size, Pages.StartingPosition position = Pages.StartingPosition.Start)
    {
        PageSize = size;
        PageStartingPosition = position;
    }

    /// <summary>
    /// Задає параметри сторінок
    /// </summary>
    /// <param name="size">Розмір сторінки</param>
    public void SetPagesSettings(int size) => PageSize = size;

    /// <summary>
    /// Розбивка на сторінки
    /// </summary>
    /// <param name="splitSelectToPagesFunc">Функція для обчислення сторінок</param>
    /// <param name="querySelect">Вибірка для задання меж</param>
    /// <param name="uniqueID">Вибраний елемент для позиціювання вибірки</param>
    /// <returns></returns>
    public async Task SplitPages(Func<UniqueID? /* Вибраний елемент */, int /* Розмір вибірки */, Task<SplitSelectToPages_Record /* Результат */>> splitSelectToPagesFunc, Query querySelect, UniqueID? uniqueID)
    {
        if (!PagesSettings.Calculated)
        {
            //Обчислення розміру вибірки
            PagesSettings.Record = await splitSelectToPagesFunc.Invoke(uniqueID, PagesSettings.PageSize);
            PagesSettings.Calculated = true;

            if (uniqueID != null && PagesSettings.Record.CurrentPage > 0)
                PagesSettings.CurrentPage = PagesSettings.Record.CurrentPage;
            else if (PagesSettings.Position == Pages.StartingPosition.End)
                PagesSettings.CurrentPage = PagesSettings.Record.Pages;
        }

        if (PagesSettings.Calculated && PagesSettings.Record.Result)
        {
            querySelect.Limit = PagesSettings.Record.PageSize;
            querySelect.Offset = PagesSettings.Record.PageSize * (PagesSettings.CurrentPage - 1);
        }
    }

    /// <summary>
    /// Вивід сторінок
    /// </summary>
    public void PagesShow()
    {
        const int offset = 5;

        //Очищення
        Widget? child = HBoxPages.GetFirstChild();
        while (child != null)
        {
            Widget? next = child.GetNextSibling();
            HBoxPages.Remove(child);
            child = next;
        }

        if ((ShowOnSinglePage && PagesSettings.Record.Pages == 1) || PagesSettings.Record.Pages > 1)
        {
            Label labelCaption = Label.New("<b>Сторінки:</b> ");
            labelCaption.UseMarkup = true;
            labelCaption.MarginEnd = 5;

            HBoxPages.Append(labelCaption);

            bool writeSpace = false;
            for (int i = 1; i <= PagesSettings.Record.Pages; i++)
                if (i == PagesSettings.CurrentPage)
                {
                    Label labelPage = Label.New($"<b>{i}</b>");
                    labelPage.UseMarkup = true;
                    labelPage.MarginStart = labelPage.MarginEnd = 20;

                    HBoxPages.Append(labelPage);
                }
                else if (i == 1 || i == PagesSettings.Record.Pages || (i > PagesSettings.CurrentPage - offset && i < PagesSettings.CurrentPage + offset))
                {
                    LinkButton link = LinkButton.New(i.ToString());
                    link.Name = i.ToString();
                    link.OnActivateLink += (_, _) =>
                    {
                        async void f() => await LoadRecords();
                        PagesSettings.CurrentPage = int.Parse(link.Name);
                        HBoxPages.Sensitive = false;
                        f();
                        return true;
                    };

                    HBoxPages.Append(link);
                    writeSpace = false;
                }
                else if (!writeSpace)
                {
                    Label labeSpace = Label.New("..");
                    labeSpace.UseMarkup = true;
                    labeSpace.MarginStart = labeSpace.MarginEnd = 20;

                    HBoxPages.Append(labeSpace);
                    writeSpace = true;
                }
        }

        HBoxPages.Sensitive = true;
    }

    #endregion

    #region Key

    /// <summary>
    /// Назва типу як задано в конфігураторі
    /// </summary>
    public string TypeName { get; set; } = "";

    /// <summary>
    /// Додатковий ключ форми журналу для налаштувань
    /// Використовується для ідентифікації форми яка відкрита наприклад із звіту
    /// </summary>
    public string? KeyForSetting { get; set; } = null;

    /// <summary>
    /// Ключ форми - текстовий ключ з типу та додаткового ключа
    /// </summary>
    public string FormKey
    {
        get => TypeName + (!string.IsNullOrEmpty(KeyForSetting) ? $".{KeyForSetting}" : "");
    }

    #endregion

    #region TypeWhere

    /// <summary>
    /// Стан відбору
    /// </summary>
    public TypeWhere TypeWhereState
    {
        get => typeWhereState;
        protected set
        {
            TypeWhere oldTypeWhereState = typeWhereState;
            typeWhereState = value;

            if (oldTypeWhereState != typeWhereState)
                OnTypeWhereStateChanged?.Invoke(null, typeWhereState);
        }
    }
    TypeWhere typeWhereState = TypeWhere.Standart;

    /// <summary>
    /// Подія яка виникає після зміни стану відбору
    /// </summary>
    event EventHandler<TypeWhere>? OnTypeWhereStateChanged = null;

    /// <summary>
    /// Типи відборів
    /// </summary>
    public enum TypeWhere
    {
        /// <summary>
        /// Стандартний
        /// </summary>
        Standart,

        /// <summary>
        /// Фільтрування
        /// </summary>
        Filter,

        /// <summary>
        /// Пошук
        /// </summary>
        Search
    }

    #endregion
}