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
using AccountingSoftware;

namespace InterfaceGtk4;

/// <summary>
/// ДовідникФормаЖурналБазовий
/// 
/// Основа для класів:
///     DirectoryFormJournalFull (ДовідникФормаЖурналПовний),
///     DirectoryFormJournalSmall (ДовідникФормаЖурналМіні),
///     DirectoryFormJournalBaseTree (ДовідникФормаЖурналБазовийДерево)
/// </summary>
[GObject.Subclass<FormJournal>]
public abstract partial class DirectoryFormJournalBase : FormJournal
{
    /// <summary>
    /// Для вибору і позиціювання
    /// </summary>
    public UniqueID? DirectoryPointerItem
    {
        get => directoryPointerItem;
        set => SelectPointerItem = directoryPointerItem = value;
    }
    UniqueID? directoryPointerItem = null;

    /// <summary>
    /// Перевизначення сховища для нового типу даних 
    /// </summary>
    public override Gio.ListStore Store { get; } = Gio.ListStore.New(DirectoryRowJournal.GetGType());

    /// <summary>
    /// Відбори по родичу або інший постійний відбір
    /// </summary>
    public List<Where>? ParentWhereList { get; set; } = null;

    /// <summary>
    /// Відбори по власнику або інший постійний відбір.
    /// Використовується функція яка повертає список для відбору щоб відбір був актуальний
    /// </summary>
    public Func<List<Where>>? OwnerWhereListFunc { get; set; } = null;

    /// <summary>
    /// Функція зворотнього виклику при виборі
    /// </summary>
    public Action<UniqueID>? CallBack_OnSelectPointer { get; set; } = null;

    /// <summary>
    /// Функція зворотнього виклику для множинного вибору
    /// </summary>
    public Action<UniqueID[]>? CallBack_OnMultipleSelectPointer { get; set; } = null;

    /// <summary>
    /// Верхній бокc для пошуку та додаткових кнопок
    /// </summary>
    protected Box HBoxTop { get; } = Box.New(Orientation.Horizontal, 0);

    /// <summary>
    /// Верхній набір меню
    /// </summary>
    protected Box HBoxToolbarTop { get; } = Box.New(Orientation.Horizontal, 0);

    /// <summary>
    /// Пошук
    /// </summary>
    protected SearchControl Search { get; } = SearchControl.New();

    /// <summary>
    /// Фільтр
    /// </summary>
    public FilterControl Filter { get; } = FilterControl.NewWithUsePeriod();

    /// <summary>
    /// Панель з двох блоків
    /// </summary>
    protected Paned HPanedTable = Paned.New(Orientation.Horizontal);

    /// <summary>
    /// Переключатель використання ієрархії для довідника з деревом
    /// </summary>
    public Switch UseHierarchy { get; } = Switch.New();

    partial void Initialize()
    {
        Box vBox = New(Orientation.Vertical, 0);

        //Кнопки
        HBoxTop.MarginBottom = 6;
        vBox.Append(HBoxTop);

        //Пошук
        {
            Search.MarginEnd = 2;
            Search.Select = async x =>
            {
                TypeWhereState = TypeWhere.Search;
                SetSearch(x);

                PagesClear();
                await LoadRecords();
            };
            Search.Clear = async () =>
            {
                TypeWhereState = TypeWhere.Standart;
                WhereList = null;

                PagesClear();
                await LoadRecords();
            };
            HBoxTop.Append(Search);
        }

        //Інформування про стан відборів
        TypeWhereStateInfo.MarginStart = 8;
        TypeWhereStateInfo.MarginEnd = 10;
        HBoxTop.Append(TypeWhereStateInfo);

        //Фільтр
        {
            Filter.MarginEnd = 2;
            Filter.Select = async () =>
            {
                TypeWhereState = TypeWhere.Filter;

                PagesClear();
                await LoadRecords();
            };
            Filter.Clear = async () =>
            {
                TypeWhereState = TypeWhere.Standart;
                WhereList = null;

                PagesClear();
                await LoadRecords();
            };
            Filter.FillFilterList = FillFilter;
        }

        CreateToolbar(vBox);

        GridModel();
        Grid.OnActivate += async (_, args) => await GridOnActivate(args.Position);

        EventControllerKey contrKey = EventControllerKey.New();
        Grid.AddController(contrKey);
        contrKey.OnKeyReleased += async (sender, args) =>
        {
            switch (args.Keyval)
            {
                //Помітка на видалення
                case Gdk.Constants.KEY_Delete:
                    {
                        await Delete();
                        break;
                    }
                //Новий
                case Gdk.Constants.KEY_Insert:
                    {
                        await OpenPageElement(true);
                        break;
                    }
            }
        };

        ScrollGrid.SetChild(Grid);
        ScrollGrid.Vexpand = ScrollGrid.Hexpand = true;
        vBox.Append(ScrollGrid);

        ScrollPages.SetChild(HBoxPages);
        vBox.Append(ScrollPages);

        HPanedTable.SetStartChild(vBox);
        HPanedTable.SetShrinkStartChild(false);
        HPanedTable.SetShrinkEndChild(false);

        Append(HPanedTable);
    }

    /// <summary>
    /// Встановлення моделі
    /// </summary>
    protected override void GridModel()
    {
        //Модель
        MultiSelection model = MultiSelection.New(Store);
        model.OnSelectionChanged += GridOnSelectionChanged;

        Grid.Model = model;
    }

    /// <summary>
    /// Перша функція яка викликається після створення форми
    /// </summary>
    public override async Task SetValue()
    {
        DefaultGrabFocus();
        await BeforeSetValue();

        //Для композитного режиму дані не загружаються
        if (!CompositeMode)
            await LoadRecords();

        RunUpdateRecords();
    }

    #region Virtual & Abstract Function

    /// <summary>
    /// Відкрити елемент
    /// </summary>
    /// <param name="IsNew">Чи це новий?</param>
    /// <param name="uniqueID">Ід об'єкту</param>
    /// <returns></returns>
    protected abstract Task OpenPageElement(bool IsNew, UniqueID? uniqueID = null);

    /// <summary>
    /// Помітка на видалення
    /// </summary>
    /// <param name="uniqueID">Ід об'єкту</param>
    /// <returns></returns>
    protected abstract Task SetDeletionLabel(UniqueID uniqueID);

    /// <summary>
    /// Копіювання
    /// </summary>
    /// <param name="uniqueID">Ід об'єкту</param>
    /// <returns></returns>
    protected abstract Task<UniqueID?> Copy(UniqueID uniqueID);

    /// <summary>
    /// Функція зворотнього виклику для перевантаження списку
    /// </summary>
    /// <param name="selectPointer">Елемент на якому треба спозиціонувати список</param>
    protected virtual async void CallBack_LoadRecords(UniqueID? selectPointer)
    {
        SelectPointerItem = selectPointer;
        await LoadRecords();
    }

    /// <summary>
    /// Формування відборів для пошуку
    /// </summary>
    /// <param name="searchText">Текст для пошуку</param>
    protected abstract void SetSearch(string searchText);

    /// <summary>
    /// Заповнити поля для фільтру
    /// </summary>
    /// <param name="filterControl">Контрол Фільтр</param>
    protected abstract void FillFilter(FilterControl filterControl);

    #endregion

    #region Grid

    /// <summary>
    /// При активації
    /// </summary>
    /// <param name="position">Позиція</param>
    protected virtual async Task GridOnActivate(uint position)
    {
        MultiSelection model = (MultiSelection)Grid.Model;
        if (model.GetObject(position) is DirectoryRowJournal row)
            if (DirectoryPointerItem == null)
                await OpenPageElement(false, row.UniqueID);
            else
            {
                CallBack_OnSelectPointer?.Invoke(row.UniqueID);

                NotebookFunc?.ClosePage(GetName());
                PopoverParent?.Hide();
            }
    }

    #endregion

    #region Toolbar

    void CreateToolbar(Box vBox)
    {
        HBoxToolbarTop.AddCssClass("toolbar-container");
        vBox.Append(HBoxToolbarTop);

        //Новий
        {
            Button button = Button.New();
            button.Child = Image.NewFromPaintable(Icon.ForMenu.New);
            button.AddCssClass("toolbar");
            button.AddCssClass("flat");
            button.MarginEnd = 5;
            button.TooltipText = "Додати";
            button.OnClicked += OnAdd;
            HBoxToolbarTop.Append(button);
        }

        //Редагувати
        {
            Button button = Button.New();
            button.Child = Image.NewFromPaintable(Icon.ForMenu.Edit);
            button.AddCssClass("toolbar");
            button.AddCssClass("flat");
            button.MarginEnd = 5;
            button.TooltipText = "Редагувати";
            button.OnClicked += OnEdit;
            HBoxToolbarTop.Append(button);
        }

        {
            Button button = Button.New();
            button.Child = Image.NewFromPaintable(Icon.ForMenu.Reload);
            button.AddCssClass("toolbar");
            button.AddCssClass("flat");
            button.MarginEnd = 5;
            button.TooltipText = "Оновити";
            button.OnClicked += OnRefresh;
            HBoxToolbarTop.Append(button);
        }

        {
            Button button = Button.New();
            button.Child = Image.NewFromPaintable(Icon.ForMenu.Copy);
            button.AddCssClass("toolbar");
            button.AddCssClass("flat");
            button.MarginEnd = 5;
            button.TooltipText = "Копіювати";
            button.OnClicked += OnCopy;
            HBoxToolbarTop.Append(button);
        }

        {
            Button button = Button.New();
            button.Child = Image.NewFromPaintable(Icon.ForMenu.Delete);
            button.AddCssClass("toolbar");
            button.AddCssClass("flat");
            button.MarginEnd = 5;
            button.TooltipText = "Видалити";
            button.OnClicked += OnDelete;
            HBoxToolbarTop.Append(button);
        }

        {
            Button button = Button.New();
            button.Child = Image.NewFromPaintable(Icon.ForButton.Find);
            button.AddCssClass("toolbar");
            button.AddCssClass("flat");
            button.MarginEnd = 5;
            button.TooltipText = "Фільтр";
            button.OnClicked += OnFilter;
            HBoxToolbarTop.Append(button);
        }

        {
            Separator separator = Separator.New(Orientation.Vertical);
            separator.MarginStart = 5;
            separator.MarginEnd = 10;
            HBoxToolbarTop.Append(separator);
        }
    }

    async void OnAdd(Button button, EventArgs args) => await OpenPageElement(true);

    async void Edit()
    {
        foreach (UniqueID uniqueID in GetSelectionUnigueID())
            await OpenPageElement(false, uniqueID);
    }

    async void OnEdit(Button button, EventArgs args) => Edit();

    async void OnRefresh(Button sender, EventArgs args) => await Refresh();

    async void OnCopy(Button button, EventArgs args)
    {
        UniqueID[] rows = GetSelectionUnigueID();
        if (rows.Length > 0)
        {
            foreach (UniqueID uniqueID in rows)
                SelectPointerItem = await Copy(uniqueID);

            PagesClear();
            await LoadRecords();
        }

        /*
        Message.Request(BasicApp, BasicForm, "Копіювання", "Копіювати вибрані елементи?", async YN =>
        {
            if (YN == Message.YesNo.Yes)
            {
                foreach (RowJournal row in rows)
                    SelectPointerItem = await Copy(row.UniqueID);

                PagesClear();
                await LoadRecords();
            }
        });
        */
    }

    async Task Delete()
    {
        UniqueID[] rows = GetSelectionUnigueID();
        if (rows.Length > 0)
        {
            foreach (UniqueID uniqueID in rows)
                await SetDeletionLabel(uniqueID);
        }

        /*
        Message.Request(BasicApp, BasicForm, "Відмітка для видалення", "Встановити або зняти відмітку для видалення для вибраних елементів?", async YN =>
        {
            if (YN == Message.YesNo.Yes)
            {
                foreach (RowJournal row in rows)
                    await SetDeletionLabel(row.UniqueID);
            }
        });
        */
    }

    async void OnDelete(Button button, EventArgs args) => await Delete();

    void OnFilter(Button button, EventArgs args)
    {
        if (!Filter.IsFilterCreated)
            Filter.CreatePopover(button);

        Filter.PopoverParent?.Popup();
    }

    #endregion

    #region ForTree

    /// <summary>
    /// Вибирати тільки вказаний тип контенту (тільки елементи, тільки папки або папки і елементи)
    /// </summary>
    public ConfigurationDirectories.HierarchicalContentType? AllowedContentSelection { get; set; } = null;

    /// <summary>
    /// Відкрита папка.
    /// Використовується при загрузці дерева щоб приховати вітку.
    /// Актуально у випадку вибору родича, щоб не можна було вибрати у якості родича відкриту папку
    /// </summary>
    public UniqueID? OpenFolder { get; set; } = null;

    /// <summary>
    /// Вставити пустий рядок в дерево
    /// Потрібно для композитного типу, коли дерево вкладається у інший довідник і слугує для відбору по родичу.
    /// </summary>
    public bool InsertEmptyFirstRow { get; set; }

    #endregion

    #region ForCompositeMode

    /// <summary>
    /// Повертає значення переключателя викристання ієрархії
    /// </summary>
    /// <returns>true або false</returns>
    public bool IsUseHierarchy() => UseHierarchy.Active;

    /// <summary>
    /// Додати переключатель використання ієрархії на форму
    /// </summary>
    protected void AddSwitchUseHierarchy()
    {
        Box vBox = Box.New(Orientation.Vertical, 0);
        vBox.MarginStart = 20;
        vBox.Valign = Align.Center;
        HBoxToolbarTop.Append(vBox);

        Box hBox = Box.New(Orientation.Horizontal, 0);
        vBox.Append(hBox);

        Label label = Label.New("Без ієрархії");
        label.MarginEnd = 5;

        hBox.Append(label);
        hBox.Append(UseHierarchy);

        UseHierarchy.OnStateSet += (_, args) =>
        {
            async void f()
            {
                PagesClear();
                await LoadRecords();
            }
            f();

            return false;
        };
    }

    #endregion
}
