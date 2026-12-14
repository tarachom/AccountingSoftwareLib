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



*/

using System.Collections.Concurrent;
using System.Reflection;
using System.Text;
using Gtk;

namespace InterfaceGtk4;

/// <summary>
/// Функції для стандартних інтерфейсів довідників або документів
/// </summary>
public static class FunctionForInterfaces
{
    /// <summary>
    /// Кеш завантажених шаблонів
    /// </summary>
    private static readonly ConcurrentDictionary<string, string> Cache = new();

    /// <summary>
    /// Читає з ресурсів ui файл і створює та повертає Builder
    /// </summary>
    /// <param name="template">Назва шаблону в ресурсах</param>
    /// <returns>Builder</returns>
    static Builder GetBuilder(string template) => Builder.NewFromString(Cache.GetOrAdd(template, x =>
    {
        GLib.Bytes bytes = AssemblyResource.Load(template);
        return Encoding.UTF8.GetString(bytes.GetRegionSpan<byte>(0, bytes.GetSize()));
    }), -1);

    #region Document

    /// <summary>
    /// Для документу базовий
    /// </summary>
    /// <returns>record DocumentElement</returns>
    public static DocumentElement ForDocument()
    {
        Builder builder = GetBuilder("DocumentBase.ui");

        Box MainBox = builder.GetObject("MainBox") as Box ?? throw new Exception();
        Box TopBox = builder.GetObject("TopBox") as Box ?? throw new Exception();
        Box TopStartBox = builder.GetObject("TopStartBox") as Box ?? throw new Exception();
        Box TopEndBox = builder.GetObject("TopEndBox") as Box ?? throw new Exception();
        Box BottomStartBox = builder.GetObject("BottomStartBox") as Box ?? throw new Exception();
        Box BottomEndBox = builder.GetObject("BottomEndBox") as Box ?? throw new Exception();
        Box CommentBox = builder.GetObject("CommentBox") as Box ?? throw new Exception();
        Notebook Notebook = builder.GetObject("Notebook") as Notebook ?? throw new Exception();

        return new()
        {
            MainBox = MainBox,
            TopBox = TopBox,
            TopStartBox = TopStartBox,
            TopEndBox = TopEndBox,
            BottomStartBox = BottomStartBox,
            BottomEndBox = BottomEndBox,
            CommentBox = CommentBox,
            Notebook = Notebook
        };
    }

    /// <summary>
    /// Для документу мінімальний
    /// </summary>
    /// <returns>record DocumentElementSmall</returns>
    public static DocumentElementSmall ForDocumentSmall()
    {
        Builder builder = GetBuilder("DocumentSmall.ui");

        Box MainBox = builder.GetObject("MainBox") as Box ?? throw new Exception();
        Box TopBox = builder.GetObject("TopBox") as Box ?? throw new Exception();
        Box TopStartBox = builder.GetObject("TopStartBox") as Box ?? throw new Exception();
        Box TopEndBox = builder.GetObject("TopEndBox") as Box ?? throw new Exception();
        Box CommentBox = builder.GetObject("CommentBox") as Box ?? throw new Exception();

        return new()
        {
            MainBox = MainBox,
            TopBox = TopBox,
            TopStartBox = TopStartBox,
            TopEndBox = TopEndBox,
            CommentBox = CommentBox,
        };
    }

    public record DocumentElement()
    {
        public required Box MainBox;
        public required Box TopBox;
        public required Box TopStartBox;
        public required Box TopEndBox;
        public required Box BottomStartBox;
        public required Box BottomEndBox;
        public required Box CommentBox;
        public required Notebook Notebook;
    }

    public record DocumentElementSmall()
    {
        public required Box MainBox;
        public required Box TopBox;
        public required Box TopStartBox;
        public required Box TopEndBox;
        public required Box CommentBox;
    }

    #endregion

    #region Directory

    /// <summary>
    /// Для довідника базовий
    /// </summary>
    /// <returns>record DirectoryElement</returns>
    public static DirectoryElement ForDirectory()
    {
        Builder builder = GetBuilder("DirectoryBase.ui");

        Box MainBox = builder.GetObject("MainBox") as Box ?? throw new Exception();
        Paned Paned = builder.GetObject("Paned") as Paned ?? throw new Exception();
        Box TopStartBox = builder.GetObject("TopStartBox") as Box ?? throw new Exception();
        Box TopEndBox = builder.GetObject("TopEndBox") as Box ?? throw new Exception();

        return new(MainBox, Paned, TopStartBox, TopEndBox);
    }

    /// <summary>
    /// Для довідника мінімальний
    /// </summary>
    /// <returns>record DirectoryElementSmall</returns>
    public static DirectoryElementSmall ForDirectorySmall()
    {
        Builder builder = GetBuilder("DirectorySmall.ui");

        Box MainBox = builder.GetObject("MainBox") as Box ?? throw new Exception();
        Box TopBox = builder.GetObject("TopBox") as Box ?? throw new Exception();
        Box TopStartBox = builder.GetObject("TopStartBox") as Box ?? throw new Exception();

        return new(MainBox, TopBox, TopStartBox);
    }

    /// <summary>
    /// Для довідника з двома блоками
    /// </summary>
    /// <returns>record DirectoryElementTwoBoxes</returns>
    public static DirectoryElementTwoBoxes ForDirectoryTwoBoxes()
    {
        Builder builder = GetBuilder("DirectoryTwoBoxes.ui");

        Box MainBox = builder.GetObject("MainBox") as Box ?? throw new Exception();
        Box TopBox = builder.GetObject("TopBox") as Box ?? throw new Exception();
        Box TopStartBox = builder.GetObject("TopStartBox") as Box ?? throw new Exception();
        Box TopEndBox = builder.GetObject("TopEndBox") as Box ?? throw new Exception();

        return new(MainBox, TopBox, TopStartBox, TopEndBox);
    }

    public record DirectoryElement(Box MainBox, Paned Paned, Box TopStartBox, Box TopEndBox);
    public record DirectoryElementSmall(Box MainBox, Box TopBox, Box TopStartBox);
    public record DirectoryElementTwoBoxes(Box MainBox, Box TopBox, Box TopStartBox, Box TopEndBox);

    #endregion

    #region Report

    /// <summary>
    /// Для звіту з двома блоками
    /// </summary>
    /// <returns>record ReportTwoBoxes</returns>
    public static ReportTwoBoxes ForReportTwoBoxes()
    {
        Builder builder = GetBuilder("ReportTwoBoxes.ui");

        Box MainBox = builder.GetObject("MainBox") as Box ?? throw new Exception();
        Box PeriodBox = builder.GetObject("PeriodBox") as Box ?? throw new Exception();
        Box PeriodStartBox = builder.GetObject("PeriodStartBox") as Box ?? throw new Exception();
        Box TopBox = builder.GetObject("TopBox") as Box ?? throw new Exception();
        Box TopStartBox = builder.GetObject("TopStartBox") as Box ?? throw new Exception();
        Box TopEndBox = builder.GetObject("TopEndBox") as Box ?? throw new Exception();

        return new(MainBox, PeriodBox, PeriodStartBox, TopBox, TopStartBox, TopEndBox);
    }

    public record ReportTwoBoxes(Box MainBox, Box PeriodBox, Box PeriodStartBox, Box TopBox, Box TopStartBox, Box TopEndBox);

    #endregion
}