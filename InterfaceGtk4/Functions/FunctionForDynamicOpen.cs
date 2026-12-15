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

/*

Функції для динамічного відкриття

*/

using Gtk;
using System.Reflection;
using AccountingSoftware;

namespace InterfaceGtk4;

/// <summary>
/// Динамічне відкриття довідників, документів, журналів і регістрів
/// </summary>
/// <param name="namespaceProgram">Простір імен програми</param>
/// <param name="namespaceCodeGeneration">Простір імен згенерованого коду</param>
/// <param name="notebookFunc">Функції управління блокнотом</param>
public abstract class FunctionForDynamicOpen(string namespaceProgram, string namespaceCodeGeneration, NotebookFunction? notebookFunc)
{
    string NamespaceProgram { get; set; } = namespaceProgram;
    string NamespaceCodeGeneration { get; set; } = namespaceCodeGeneration;
    NotebookFunction? NotebookFunc { get; set; } = notebookFunc;
    Assembly ExecutingAssembly { get; } = Assembly.GetCallingAssembly();

    /// <summary>
    /// Функція відкриває журнал
    /// </summary>
    /// <param name="typeJournal">Тип</param>
    /// <param name="uniqueID">Елемент для позиціювання</param>
    public async Task<bool> OpenJournalByType(string typeJournal, UniqueID? uniqueID = null)
    {
        object? instance;

        try
        {
            instance = ExecutingAssembly.CreateInstance($"{NamespaceProgram}.Журнал_{typeJournal}");
        }
        catch (Exception ex)
        {
            await Message.Info(NotebookFunc?.BasicForm, ex.Message);
            return false;
        }

        if (instance != null)
        {
            dynamic journal = instance;

            //Документ який потрібно виділити в списку
            journal.SelectPointerItem = uniqueID;

            NotebookFunc?.CreatePage(typeJournal, journal);
            journal.SetValue();
            return true;
        }
        else
            return false;
    }

    /// <summary>
    /// Функція відкриває список довідника або сам елемент
    /// </summary>
    /// <param name="typeDir">Тип</param>
    /// <param name="uniqueID">Елемент для позиціонування</param>
    /// <param name="typeForm">Тип форми</param>
    public async Task<bool> OpenDirectoryByType(string typeDir, UniqueID? uniqueID = null, TypeForm typeForm = TypeForm.Journal)
    {
        switch (typeForm)
        {
            case TypeForm.Journal:
                {
                    object? instance = null;

                    try
                    {
                        /*
                            Старий варіант
                            directoryInstance = ExecutingAssembly.CreateInstance($"{NamespaceProgram}.{typeDir}_Список");
                        */

                        Type? list = ExecutingAssembly.GetType($"{NamespaceProgram}.{typeDir}_Список");
                        if (list != null)
                            instance = list.InvokeMember("New", BindingFlags.InvokeMethod, null, list, null);
                    }
                    catch (Exception ex)
                    {
                        await Message.Info(NotebookFunc?.BasicForm, ex.Message);
                        return false;
                    }

                    if (instance != null)
                    {
                        dynamic directory = instance;

                        //Елемент який потрібно виділити в списку
                        directory.SelectPointerItem = uniqueID;

                        //Заголовок журналу
                        string listName = "Список";

                        Type? directoryConst = ExecutingAssembly.GetType($"{NamespaceCodeGeneration}.Довідники.{typeDir}_Const");
                        if (directoryConst != null)
                            listName = directoryConst.GetField("FULLNAME")?.GetValue(null)?.ToString() ?? listName;

                        NotebookFunc?.CreatePage(listName, directory);
                        directory.SetValue();

                        return true;
                    }
                    else
                        return false;
                }
            case TypeForm.Element:
                {
                    Type? directoryFunction = ExecutingAssembly.GetType($"{NamespaceProgram}.{typeDir}_Функції");
                    directoryFunction?.GetMethod("OpenPageElement", BindingFlags.Public | BindingFlags.Static)?.Invoke(directoryFunction, [false, uniqueID, null, null]);

                    return true;
                }
        }

        return false;
    }

    /// <summary>
    /// Функція відкриває список докуменів або сам документ
    /// </summary>
    /// <param name="typeDoc">Тип документу</param>
    /// <param name="uniqueID">Елемент для позиціювання</param>
    /// <param name="keyForSetting">Додатковий ключ для налаштуваннь користувача</param>
    /// <param name="typeForm">Тип форми</param>
    public async Task<bool> OpenDocumentByType(string typeDoc, UniqueID? uniqueID = null, string keyForSetting = "", TypeForm typeForm = TypeForm.Journal)
    {
        switch (typeForm)
        {
            case TypeForm.Journal:
                {
                    object? instance = null;

                    try
                    {
                        /*
                            Старий варіант
                            documentInstance = ExecutingAssembly.CreateInstance($"{NamespaceProgram}.{typeDoc}_Список");
                        */

                        Type? list = ExecutingAssembly.GetType($"{NamespaceProgram}.{typeDoc}_Список");
                        if (list != null)
                            instance = list.InvokeMember("New", BindingFlags.InvokeMethod, null, list, null);

                    }
                    catch (Exception ex)
                    {
                        await Message.Info(NotebookFunc?.BasicForm, ex.Message);
                        return false;
                    }

                    if (instance != null)
                    {
                        dynamic document = instance;

                        //Елемент який потрібно виділити в списку
                        document.SelectPointerItem = uniqueID;

                        //Заголовок журналу
                        string listName = "Список";

                        Type? documentConst = ExecutingAssembly.GetType($"{NamespaceCodeGeneration}.Документи.{typeDoc}_Const");
                        if (documentConst != null)
                            listName = documentConst.GetField("FULLNAME")?.GetValue(null)?.ToString() ?? listName;

                        //Додатковий ключ для налаштувань
                        if (!string.IsNullOrEmpty(keyForSetting))
                            document.KeyForSetting = keyForSetting;

                        NotebookFunc?.CreatePage(listName, document);
                        document.SetValue();

                        return true;
                    }
                    else
                        return false;
                }
            case TypeForm.Element:
                {
                    Type? documentFunction = ExecutingAssembly.GetType($"{NamespaceProgram}.{typeDoc}_Функції");
                    documentFunction?.GetMethod("OpenPageElement", BindingFlags.Public | BindingFlags.Static)?.Invoke(documentFunction, [false, uniqueID, null, null]);

                    return true;
                }
        }

        return false;
    }

    /// <summary>
    /// Відкриває довідник або документ по повному типу
    /// </summary>
    /// <param name="pointerType">Повний тип - Документи.* або Довідники.*</param>
    /// <param name="uniqueID">Ідентифікатор</param>
    /// <param name="keyForSetting">Ключ для налаштування користувача</param>
    /// <param name="typeForm">Тип форми яку треба відкрити</param>
    public async Task<bool> OpenDirectoryOrDocument(string pointerType, UniqueID? uniqueID = null, string keyForSetting = "", TypeForm typeForm = TypeForm.Journal)
    {
        var (r, group, type) = Configuration.PointerParse(pointerType, out _);
        if (r)
        {
            if (group == "Довідники")
                await OpenDirectoryByType(type, uniqueID, typeForm);
            else if (group == "Документи")
                await OpenDocumentByType(type, uniqueID, keyForSetting, typeForm);
        }

        return false;
    }

    /// <summary>
    /// Функція відкриває регістр відомостей
    /// </summary>
    /// <param name="typeReg">Назва</param>
    /// <param name="uniqueID">Елемент який потрібно виділити в списку</param>
    public async Task<bool> OpenRegisterInformationByType(string typeReg, UniqueID? uniqueID = null)
    {
        object? instance = null;

        try
        {
            /*
            Старий варіант
            instance = ExecutingAssembly.CreateInstance($"{NamespaceProgram}.РегістриВідомостей.{typeReg}_Список");
            */

            Type? list = ExecutingAssembly.GetType($"{NamespaceProgram}.РегістриВідомостей.{typeReg}_Список");
            if (list != null)
                instance = list.InvokeMember("New", BindingFlags.InvokeMethod, null, list, null);
        }
        catch (Exception ex)
        {
            await Message.Info(NotebookFunc?.BasicForm, ex.Message);
            return false;
        }

        if (instance != null)
        {
            dynamic register = instance;

            //Елемент який потрібно виділити в списку
            register.SelectPointerItem = uniqueID;

            //Заголовок
            string listName = "Список";

            Type? documentConst = ExecutingAssembly.GetType($"{NamespaceCodeGeneration}.РегістриВідомостей.{typeReg}_Const");
            if (documentConst != null)
                listName = documentConst.GetField("FULLNAME")?.GetValue(null)?.ToString() ?? listName;

            NotebookFunc?.CreatePage(listName, () => register);
            register.SetValue();

            return true;
        }
        else
            return false;
    }

    /// <summary>
    /// Функція відкриває регістр накопичення
    /// </summary>
    /// <param name="typeReg">Назва</param>
    /// <param name="uniqueID">Елемент який потрібно виділити в списку</param>
    public async Task<bool> OpenRegisterAccumulationByType(string typeReg, UniqueID? uniqueID = null)
    {
        object? instance = null;

        try
        {
            /*
            Старий варіант
            instance = ExecutingAssembly.CreateInstance($"{NamespaceProgram}.РегістриНакопичення.{typeReg}_Список");
            */

            Type? list = ExecutingAssembly.GetType($"{NamespaceProgram}.РегістриНакопичення.{typeReg}_Список");
            if (list != null)
                instance = list.InvokeMember("New", BindingFlags.InvokeMethod, null, list, null);
        }
        catch (Exception ex)
        {
            await Message.Info(NotebookFunc?.BasicForm, ex.Message);
            return false;
        }

        if (instance != null)
        {
            dynamic register = instance;

            //Елемент який потрібно виділити в списку
            register.SelectPointerItem = uniqueID;

            //Заголовок
            string listName = "Список";

            Type? documentConst = ExecutingAssembly.GetType($"{NamespaceCodeGeneration}.РегістриНакопичення.{typeReg}_Const");
            if (documentConst != null)
                listName = documentConst.GetField("FULLNAME")?.GetValue(null)?.ToString() ?? listName;

            NotebookFunc?.CreatePage(listName, () => register);
            register.SetValue();

            return true;
        }
        else
            return false;
    }

    /// <summary>
    /// Список документів для журналу у спливаючому вікні
    /// </summary>
    /// <param name="parent">Прив'язка Popover</param>
    /// <param name="allowDocument">Колекція</param>
    public void OpenDocumentListForJournal(Widget parent, Dictionary<string, string> allowDocument)
    {
        Box vBox = Box.New(Orientation.Vertical, 0);

        foreach (KeyValuePair<string, string> typeDoc in allowDocument)
        {
            LinkButton lb = LinkButton.New(typeDoc.Value);
            lb.Halign = Align.Start;
            lb.OnActivateLink += (sender, args) =>
            {
                async void f() => await OpenDocumentByType(typeDoc.Key, new UniqueID());
                f();
                return true;
            };

            vBox.Append(lb);
        }

        Popover popover = Popover.New();
        popover.SetParent(parent);
        popover.MarginTop = popover.MarginEnd = popover.MarginBottom = popover.MarginStart = 2;
        popover.SetChild(vBox);

        popover.Show();
    }

    /// <summary>
    /// Тип форми яка відкривається
    /// </summary>
    public enum TypeForm
    {
        Journal,
        Element
    }
}