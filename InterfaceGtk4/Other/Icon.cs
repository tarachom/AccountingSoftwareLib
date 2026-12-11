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

using Gdk;
using Gtk;

namespace InterfaceGtk4.Icon;

public class Icon
{
    public static Texture Load(string name) => Texture.NewFromBytes(AssemblyResource.Load(name));
}

public static class ForMenu
{
    public static Texture Copy { get; } = Icon.Load("svg/copy.svg");
    public static Texture Delete { get; } = Icon.Load("svg/delete.svg");
    public static Texture Edit { get; } = Icon.Load("svg/edit.svg");
    public static Texture New { get; } = Icon.Load("svg/new.svg");
    public static Texture Reload { get; } = Icon.Load("svg/reload.svg");
}

/// <summary>
/// Для лівого меню
/// </summary>
public static class ForLeftMenu
{
    public static Texture Directory { get; } = Icon.Load("left_menu/directory.png");
    public static Texture Documents { get; } = Icon.Load("left_menu/documents.png");
    public static Texture Reports { get; } = Icon.Load("big/report.png");
    public static Texture Journal { get; } = Icon.Load("left_menu/journal.png");
    public static Texture Preferences { get; } = Icon.Load("left_menu/preferences.png");
    public static Texture Register { get; } = Icon.Load("left_menu/register.png");
    public static Texture Service { get; } = Icon.Load("left_menu/service.png");
    public static Texture Working { get; } = Icon.Load("left_menu/working.png");
}

/// <summary>
/// Для форм
/// </summary>
public static class ForForm
{
    public static Texture General { get; } = Icon.Load("ico/form.ico");
    public static Texture Configurator { get; } = Icon.Load("ico/configurator.ico");
}

/// <summary>
/// Для кнопок
/// </summary>
public static class ForButton
{
    public static Texture Find { get; } = Icon.Load("16/find.png");
    public static Texture Clean { get; } = Icon.Load("16/clean.png");
}

/// <summary>
/// Для інформування
/// </summary>
public static class ForInformation
{
    public static Texture Ok { get; } = Icon.Load("16/ok.png");
    public static Texture Error { get; } = Icon.Load("16/error.png");
    public static Texture Info { get; } = Icon.Load("16/info.png");

    public static Texture Lock { get; } = Icon.Load("16/lock.png");
    public static Texture Key { get; } = Icon.Load("16/key.png");
    public static Texture Synchronizing { get; } = Icon.Load("16/synchronizing.png");

    public static Texture Check { get; } = Icon.Load("16/check.png");
    public static Texture Grid { get; } = Icon.Load("16/grid.png");
    public static Texture GoUp { get; } = Icon.Load("16/goup.png");
}

/// <summary>
/// Для інформування великі
/// </summary>
public static class ForInformationBig
{
    public static Texture Error { get; } = Icon.Load("big/error.png");
    public static Texture Ok { get; } = Icon.Load("big/ok.png");
    public static Texture File { get; } = Icon.Load("big/report.png");
}

/// <summary>
/// Для табличного списку
/// </summary>
public static class ForTabularLists
{
    public static Texture Normal { get; } = Icon.Load("16/doc.png");
    public static Texture Delete { get; } = Icon.Load("16/doc_delete.png");
}

/// <summary>
/// Для дерева
/// </summary>
public static class ForTree
{
    public static Texture Normal { get; } = Icon.Load("16/folder.png");
    public static Texture Delete { get; } = Icon.Load("16/folder_delete.png");
}

/// <summary>
/// Для конфігуратора
/// </summary>
public static class ForConfigurator
{
    public static Texture Table { get; } = Icon.Load("conf/table.png");
    public static Texture Document { get; } = Icon.Load("conf/document.png");
    public static Texture Register { get; } = Icon.Load("conf/register.png");
    public static Texture Fields { get; } = Icon.Load("conf/fields.png");
    public static Texture RegFields { get; } = Icon.Load("conf/reg_fields.png");
    public static Texture Calculator { get; } = Icon.Load("conf/calculator.png");
    public static Texture Field { get; } = Icon.Load("conf/field.png");
    public static Texture List { get; } = Icon.Load("conf/list.png");
    public static Texture Const { get; } = Icon.Load("conf/const.png");
    public static Texture Func { get; } = Icon.Load("conf/func.png");
    public static Texture Form { get; } = Icon.Load("conf/form.png");
    public static Texture Journal { get; } = Icon.Load("conf/journal.png");
    public static Texture Sheets { get; } = Icon.Load("conf/sheets.png");
    public static Texture CSharp { get; } = Icon.Load("conf/csharp.png");
}