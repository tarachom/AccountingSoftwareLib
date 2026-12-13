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
using System.Globalization;

namespace InterfaceGtk4;

/// <summary>
/// Клітинка табличної частини - Число з комою
/// </summary>
[GObject.Subclass<Box>]
public partial class NumericTablePartCell : Box
{
    Box hBox = New(Orientation.Horizontal, 0);
    Entry entry = Entry.New();
    NumberFormatInfo numberFormatUA = new CultureInfo("uk-UA", false).NumberFormat;

    partial void Initialize()
    {
        SetOrientation(Orientation.Vertical);

        numberFormatUA.NumberGroupSeparator = " ";
        numberFormatUA.NumberDecimalSeparator = ",";
        numberFormatUA.NumberDecimalDigits = 2;

        entry.OnChanged += (_, _) => IsValid();
        entry.Vexpand = entry.Hexpand = true;
        entry.SetAlignment(0.5f);
        hBox.Append(entry);

        Append(hBox);
        AddCssClass("numeric");
    }

    public static NumericTablePartCell New() => NewWithProperties([]);

    public decimal Value
    {
        get => value_;
        set
        {
            if (value_ != value)
            {
                value_ = value;
                entry.SetText(value_ == 0 ? "" : value.ToString("#,##0.##", numberFormatUA));
                entry.TooltipText = entry.GetText();
            }
        }
    }
    decimal value_ = 0;

    /// <summary>
    /// Функція яка викликається після зміни
    /// </summary>
    public Action? OnСhanged { get; set; } = null;

    /// <summary>
    /// Додаткова валідація числа
    /// </summary>
    public Predicate<decimal>? Validate { get; set; } = null;

    void IsValid()
    {
        foreach (var cssclass in entry.CssClasses)
            entry.RemoveCssClass(cssclass);

        if (string.IsNullOrEmpty(entry.Text_))
        {
            value_ = 0;
            OnСhanged?.Invoke();
            return;
        }

        if (decimal.TryParse(entry.Text_, NumberStyles.Number, numberFormatUA, out decimal value) &&
           //Або валідація не задана, або якщо задана тоді має виконуватися
           (Validate == null || Validate.Invoke(value)))
        {
            value_ = value;
            OnСhanged?.Invoke();
        }
        else
            entry.AddCssClass("error");
    }
}