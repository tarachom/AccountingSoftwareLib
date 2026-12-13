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
using Gdk;
using GObject;

namespace InterfaceGtk4;

/// <summary>
/// Кнопка з іконкою і текстом
/// </summary>
[Subclass<Button>("ImageLabelButton")]
[Template<AssemblyResource>("ImageLabelButton.ui")]
public partial class ImageLabelButton : Button
{
    [Connect("image")] protected Image image;
    [Connect("label")] protected Label label;

    public static new ImageLabelButton New() => NewWithProperties([]);
    public static ImageLabelButton NewWithImageAndText(Texture? texture, string? text)
    {
        ImageLabelButton w = NewWithProperties([]);
        w.SetImageAndText(texture, text);
        return w;
    }

    public static ImageLabelButton NewWithImageAndText(string name, string? text, string? imageCssClass = null)
    {
        ImageLabelButton w = NewWithProperties([]);
        w.SetImageAndText(name, text);
        if (imageCssClass != null) w.image.AddCssClass(imageCssClass);
        return w;
    }

    public void SetImageAndText(string name, string? text)
    {
        image.SetFromIconName(name);
        label.SetText(text ?? "");
    }

    public void SetImageAndText(Texture? texture, string? text)
    {
        image.SetFromPaintable(texture);
        label.SetText(text ?? "");
    }
}