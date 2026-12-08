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
/// ДовідникФормаЕлемент
/// </summary>
[GObject.Subclass<FormElement>]
public abstract partial class DirectoryFormElement : FormElement
{
    /// <summary>
    /// Функція зворотнього виклику для вибору елементу
    /// Використовується коли потрібно новий елемент зразу вибрати
    /// </summary>
    public Action<UniqueID>? CallBack_OnSelectPointer { get; set; } = null;

    /// <summary>
    /// Горизонтальний бокс для кнопок
    /// </summary>
    protected Box HBoxTop = Box.New(Orientation.Horizontal, 0);

    /// <summary>
    /// Кнопки "Зберегти та закрити", "Зберегти"
    /// </summary>
    Button bSaveAndClose = Button.NewWithLabel("Зберегти та закрити");
    Button bSave = Button.NewWithLabel("Зберегти");

    partial void Initialize()
    {
        bSaveAndClose.MarginEnd = bSave.MarginEnd = 10;

        bSaveAndClose.OnClicked += (_, _) => BeforeAndAfterSave(true);
        HBoxTop.Append(bSaveAndClose);

        bSave.OnClicked += (_, _) => BeforeAndAfterSave();
        HBoxTop.Append(bSave);

        //Лінки: Проводки та В журналі
        CreateLinks(HBoxTop, [
            new("В списку", async () => { if (UniqueID != null) await InJournal(UniqueID); })
        ]);

        //Індикатор стану блокування
        HBoxTop.Append(LockInfo);

        Append(HBoxTop);

        BuildInterface();
    }

    public override async Task SetValue()
    {
        //Блокування
        {
            if (NotebookFunc != null && Element != null)
                await NotebookFunc.AddLockObjectFunc(GetName(), Element);

            //Інформування
            LockInfo.Element = Element;
            await LockInfo.LockInfo();

            if (Element != null && !await Element.IsLock())
                bSaveAndClose.Sensitive = bSave.Sensitive = false;
        }

        DefaultGrabFocus();

        NotebookFunc?.SpinnerOn(GetName());

        await AssignValueStart();
        await AssignValue();
        await AssignValueEnd();
        
        NotebookFunc?.SpinnerOff(GetName());
    }

    /// <summary>
    /// Функція обробки перед збереження та після збереження
    /// </summary>
    /// <param name="closePage"></param>
    async void BeforeAndAfterSave(bool closePage = false)
    {
        bool isNew = IsNew;

        NotebookFunc?.SensitivePage(GetName(), false);
        NotebookFunc?.SpinnerOn(GetName());

        GetValueStart();
        GetValue();
        GetValueEnd();

        bool isSave = await Save();

        NotebookFunc?.SpinnerOff(GetName());
        NotebookFunc?.SensitivePage(GetName(), true);

        if (isSave)
        {
            if (CallBack_OnSelectPointer != null && UniqueID != null)
                CallBack_OnSelectPointer.Invoke(UniqueID);

            if (isNew)
                CallBack_LoadRecords?.Invoke(UniqueID);

            if (closePage)
                NotebookFunc?.ClosePage(GetName());
            else
                NotebookFunc?.RenamePage(Caption, GetName());
        }
    }

    #region Abstract Function

    /// <summary>
    /// Знайти в журналі
    /// </summary>
    protected abstract Task InJournal(UniqueID uniqueID);

    #endregion
}