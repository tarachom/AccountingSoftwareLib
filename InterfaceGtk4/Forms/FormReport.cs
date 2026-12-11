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

namespace InterfaceGtk4;

/// <summary>
/// Основа для класів:
///     Звіт (Звіт)
/// </summary>
[GObject.Subclass<Form>]
public abstract partial class FormReport : Form
{
    /// <summary>
    /// Верхній блок для кнопок
    /// </summary>
    protected Box HBoxTop = New(Orientation.Horizontal, 0);

    /// <summary>
    /// Середній блок
    /// </summary>
    protected Box HBoxBody = New(Orientation.Horizontal, 0);

    protected NotebookFunction NotebookFuncReport { get; } = new NotebookFunction();

    partial void Initialize()
    {
        //Кнопки
        HBoxTop.MarginBottom = 10;
        Append(HBoxTop);

        //Середній блок
        HBoxBody.MarginBottom = 10;
        Append(HBoxBody);

        BuildInterface(HBoxBody);

        //Блокнот
        Append(NotebookFuncReport.CreateNotebook(null, true));
    }

    #region Abstract Function

    /// <summary>
    /// Побудова інтерфейсу
    /// </summary>
    protected virtual void BuildInterface(Box box) { }

    /// <summary>
    /// Присвоєння значень
    /// </summary>
    public virtual Task SetValue()=> Task.CompletedTask;

    #endregion
}