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

Звіт сторінка

*/

using Gtk;
using GObject;

namespace InterfaceGtk4;

/// <summary>
/// Сторінка звіту
/// </summary>
[Subclass<Box>("ReportPage")]
[Template<AssemblyResource>("ReportPage.ui")]
public partial class ReportPage : Box
{
    [Connect("button_action")] Button buttonAction;
    [Connect("button_export_excel")] Button buttonExportExcel;
    [Connect("vbox_head")] Box vBoxHead;
    [Connect("column_view")] ColumnView columnView;

    partial void Initialize()
    {
        buttonExportExcel.OnClicked += async (_, _) =>
        {
            buttonExportExcel.Sensitive = false;
            
            if (OnExcel != null)
                await OnExcel.Invoke();

            buttonExportExcel.Sensitive = true;
        };
    }

    public static ReportPage New() => NewWithProperties([]);

    /// <summary>
    /// Процедура для вигрузки в ексель
    /// </summary>
    public Func<Task>? OnExcel { get; set; }

    /// <summary>
    /// Створення колонок із налаштувань та заповнення даними
    /// </summary>
    public void Create<T>(IEnumerable<Report.Columns<T>> columns, IEnumerable<T> rows) where T : GObject.Object, GTypeProvider
    {
        //Створення колонок
        {
            foreach (var column in columns)
            {
                SignalListItemFactory factory = SignalListItemFactory.New();
                factory.OnSetup += (_, args) =>
                {
                    if (args.Object is not ListItem listItem) return;
                    //Створення клітинки з функції
                    listItem.Child = column.Cell();
                };
                factory.OnBind += (_, args) =>
                {
                    if (args.Object is not ListItem listItem) return;
                    if (listItem.Child is IReportCell cell && listItem.Item is T row)
                    {
                        cell.SetValue(column.Value(row)); //Встановлення значень
                        cell.Row = row; //Поточний рядок
                    }
                };
                factory.OnUnbind += (_, args) =>
                {
                    if (args.Object is not ListItem listItem) return;
                    if (listItem.Child is IReportCell cell)
                    {
                        cell.SetValue(null); //Обнулення значень
                        cell.Row = null; //Обнулення поточна рядка
                    }
                };

                ColumnViewColumn columnItem = ColumnViewColumn.New(column.Title, factory);
                if (column.FixedWidth.HasValue) columnItem.FixedWidth = column.FixedWidth.Value;
                if (column.Visible.HasValue) columnItem.Visible = column.Visible.Value;
                columnItem.Resizable = true;

                columnView.AppendColumn(columnItem);
            }

            {
                /* Пуста колонка для заповнення вільного простору */
                ColumnViewColumn columnItem = ColumnViewColumn.New(null, null);
                columnItem.Resizable = columnItem.Expand = true;
                columnView.AppendColumn(columnItem);
            }
        }

        //Сховище
        Gio.ListStore Store = Gio.ListStore.New(T.GetGType());
        columnView.Model = MultiSelection.New(Store);

        //Заповнення даними
        Store.Splice(0, Store.GetNItems(), [.. rows], (uint)rows.Count());
    }
}