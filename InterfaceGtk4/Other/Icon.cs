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

using GdkPixbuf;

namespace InterfaceGtk4.Icon;

/// <summary>
/// Для форм
/// </summary>
public static class ForForm
{
    public static string General { get; } = $"{AppContext.BaseDirectory}images/form.ico";
    public static string Configurator { get; } = $"{AppContext.BaseDirectory}images/configurator.ico";
}

/// <summary>
/// Для кнопок
/// </summary>
public static class ForButton
{
    public static Pixbuf? Find { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/find.png");
    public static Pixbuf? Clean { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/clean.png");
    public static Pixbuf? Doc { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/doc.png");
}

/// <summary>
/// Для інформування
/// </summary>
public static class ForInformation
{
    public static Pixbuf? Ok { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/16/ok.png");
    public static Pixbuf? Error { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/16/error.png");

    public static Pixbuf? Info { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/16/info.png");
    public static Pixbuf? Lock { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/16/lock.png");
    public static Pixbuf? Key { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/16/key.png");
    public static Pixbuf? Synchronizing { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/16/synchronizing.png");

    public static Pixbuf? Check { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/16/check.png");
    public static Pixbuf? Grid { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/16/grid.png");
    public static Pixbuf? GoUp { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/16/goup.png");
}

/// <summary>
/// Для інформування великі
/// </summary>
public static class ForInformationBig
{
    public static Pixbuf? Error { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/error.png");
    public static Pixbuf? Ok { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/ok.png");
    public static Pixbuf? File { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/report.png");
}

/// <summary>
/// Для табличного списку
/// </summary>
public static class ForTabularLists
{
    public static Pixbuf? Normal { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/doc.png");
    public static Pixbuf? Delete { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/doc_delete.png");
}

/// <summary>
/// Для дерева
/// </summary>
public static class ForTree
{
    public static Pixbuf? Normal { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/folder.png");
    public static Pixbuf? Delete { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/folder_delete.png");
}

public static class ForConfigurator
{
    public static Pixbuf? Table { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/table.png");
    public static Pixbuf? Document { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/document.png");
    public static Pixbuf? Register { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/register.png");
    public static Pixbuf? Fields { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/fields.png");
    public static Pixbuf? RegFields { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/reg_fields.png");
    public static Pixbuf? Calculator { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/calculator.png");
    public static Pixbuf? Field { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/field.png");
    public static Pixbuf? List { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/list.png");
    public static Pixbuf? Const { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/const.png");
    public static Pixbuf? Func { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/func.png");
    public static Pixbuf? Form { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/form.png");
    public static Pixbuf? Journal { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/journal.png");
    public static Pixbuf? Sheets { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/sheets.png");
    public static Pixbuf? CSharp { get; } = Pixbuf.NewFromFile($"{AppContext.BaseDirectory}images/conf/csharp.png");
}