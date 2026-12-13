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
/// Кнопка з іконкою
/// </summary>
[Subclass<Button>("ImageButton")]
[Template<AssemblyResource>("ImageButton.ui")]
public partial class ImageButton : Button
{
    [Connect("image")] protected Image image;

    public static new ImageButton New() => NewWithProperties([]);
    public static ImageButton NewWithImage(Texture? texture)
    {
        ImageButton w = NewWithProperties([]);
        w.SetImage(texture);
        return w;
    }

    public static ImageButton NewWithImage(string name)
    {
        ImageButton w = NewWithProperties([]);
        w.SetImage(name);
        return w;
    }

    public void SetImage(string name) => image.SetFromIconName(name);
    public void SetImage(Texture? texture) => image.SetFromPaintable(texture);
}