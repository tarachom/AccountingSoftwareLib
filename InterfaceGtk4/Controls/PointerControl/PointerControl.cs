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
using GObject;
//using AccountingSoftware;

namespace InterfaceGtk4;

/// <summary>
/// Основа для контрола Вказівник
/// </summary>
[Subclass<Box>("PointerControl")]
[Template<AssemblyResource>("PointerControl.ui")]
public partial class PointerControl : Box
{
    [Connect("label_caption")] Label labelCaption;
    [Connect("hbox")] protected Box HBox;
    [Connect("entry_presentation")] Entry entryPresentation;
    [Connect("button_open")] Button buttonOpen;
    [Connect("button_clear")] Button buttonClear;

    partial void Initialize()
    {
        buttonOpen.Child = Image.NewFromPaintable(Icon.ForButton.Find);
        buttonOpen.OnClicked += OpenSelect;

        buttonClear.Child = Image.NewFromPaintable(Icon.ForButton.Clean);
        buttonClear.OnClicked += OnClear;
    }

    #region Virtual Function

    protected virtual void OpenSelect(Button button, EventArgs args) { }
    protected virtual void OnClear(Button button, EventArgs args) { }

    #endregion

    /// <summary>
    /// Функція яка викликається перед відкриттям вибору
    /// </summary>
    public Action? BeforeClickOpenFunc { get; set; } = null;

    /// <summary>
    /// Функція яка викликається після вибору.
    /// </summary>
    public Action? AfterSelectFunc { get; set; } = null;

    /// <summary>
    /// Функція яка викликається після очищення.
    /// </summary>
    public Action? AfterClearFunc { get; set; } = null;

    /// <summary>
    /// Назва
    /// </summary>
    public string Caption
    {
        get => labelCaption.GetText();
        set
        {
            string txt = value.Trim();
            if (!string.IsNullOrEmpty(txt) && !txt.EndsWith(':')) txt += ":";

            labelCaption.SetText(txt);
        }
    }

    /// <summary>
    /// Ширина тексту
    /// </summary>
    public int WidthPresentation
    {
        get => entryPresentation.WidthRequest;
        set => entryPresentation.WidthRequest = value;
    }

    /// <summary>
    /// Встановлення тексту
    /// </summary>
    protected string Presentation
    {
        get => entryPresentation.GetText();
        set
        {
            entryPresentation.SetText(value);
            entryPresentation.TooltipText = value;
        }
    }

    /// <summary>
    /// Встановлення додаткового стилю
    /// </summary>
    public string CssClass
    {
        set
        {
            foreach (var className in entryPresentation.GetCssClasses())
                entryPresentation.RemoveCssClass(className);

            if (!string.IsNullOrEmpty(value))
                entryPresentation.AddCssClass(value);
        }
    }

    /// <summary>
    /// Доступність кнопки очищення
    /// </summary>
    public bool ClearSensetive
    {
        set => buttonClear.Sensitive = value;
    }
}