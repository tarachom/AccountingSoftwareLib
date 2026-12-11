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

Пошук з виводом результатів у таб частину

*/

using Gtk;
using Gdk;

namespace InterfaceGtk4;

/// <summary>
/// Контрол для пошуку
/// </summary>
[GObject.Subclass<Box>(nameof(SearchControl))]
public partial class SearchControl : Box
{
    SearchEntry entrySearch = SearchEntry.New();

    partial void Initialize()
    {
        SetOrientation(Orientation.Horizontal);
        AddCssClass("linked");

        EventControllerKey controller = EventControllerKey.New();
        entrySearch.AddController(controller);
        controller.OnKeyReleased += (sender, args) =>
        {
            if (args.Keyval == Gdk.Constants.KEY_Return || args.Keyval == Gdk.Constants.KEY_KP_Enter)
                Search();
        };

        entrySearch.WidthRequest = 200;
        //entrySearch.MarginEnd = 2;
        Append(entrySearch);

        Button bSearch = Button.New();
        bSearch.Child = Image.NewFromPaintable(Icon.ForButton.Find);
        //bSearch.MarginEnd = 2;
        bSearch.OnClicked += (_, _) => Search();
        Append(bSearch);

        Button bClear = Button.New();
        bClear.Child = Image.NewFromPaintable(Icon.ForButton.Clean);
        bClear.OnClicked += (_, _) => Clear?.Invoke();
        Append(bClear);
    }

    public static SearchControl New() => NewWithProperties([]);

    void Search()
    {
        string txt = entrySearch.GetText().Trim();

        if (ToLower)
            txt = txt.ToLower();

        if (txt.Length >= MinLength)
            Select?.Invoke("%" + txt.Replace(" ", "%") + "%");
    }

    public Action<string>? Select { get; set; } = null;
    public Action? Clear { get; set; } = null;

    public int MinLength { get; set; } = 1;
    public bool ToLower { get; set; } = true;

    public string Text
    {
        get => entrySearch.GetText();
    }
}