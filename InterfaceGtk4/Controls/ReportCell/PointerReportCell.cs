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

using GObject;
using AccountingSoftware;

namespace InterfaceGtk4;

[Subclass<LabelReportCell>("PointerReportCell")]
public partial class PointerReportCell : LabelReportCell
{
    public static new PointerReportCell New() => NewWithProperties([]);

    public Pointer? Pointer { get; set; } = null;

    public override void SetValue(params ReadOnlySpan<object?> p)
    {
        if (p is { Length: > 0 })
        {
            if (p[0] is Pointer pointer)
            {
                Pointer = pointer;
                label.SetText(pointer.Name);
            }
            else
                label.SetText(p[0]?.ToString() ?? string.Empty);
        }
        else
            label.SetText(string.Empty);
    }
}