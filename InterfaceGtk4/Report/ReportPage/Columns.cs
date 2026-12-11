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

namespace InterfaceGtk4.Report;

/// <summary>
/// Налаштування колонки для звіту
/// T - модель даних
/// </summary>
public record Columns<T> where T : GObject.Object
{
    /// <summary>
    /// Заголовок колонки
    /// </summary>
    public string Title { get; set; } = "";

    public bool? Visible { get; set; } = null;
    public int? FixedWidth { get; set; } = null;

    /// <summary>
    /// Функція створення клітинки
    /// </summary>
    public required Func<Widget> Cell { get; init; }

    /// <summary>
    /// Функція заповнення даними
    /// </summary>
    public required Func<T, object?[]?> Value { get; init; }

    public T? Row { get; init; } = null;
}