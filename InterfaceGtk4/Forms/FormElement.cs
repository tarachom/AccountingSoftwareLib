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

using AccountingSoftware;

namespace InterfaceGtk4;

/// <summary>
/// Основа для класів:
///      ДовідникФормаЕлемент, 
///      ДокументФормаЕлемент, 
///      РегістриВідомостейФормаЕлемент
/// </summary>
[GObject.Subclass<Form>]
public abstract partial class FormElement : Form
{
    /// <summary>
    /// Об'єкт який привязується до форми
    /// </summary>
    protected AccountingSoftware.Object? Element { get; set; } = null;

    /// <summary>
    /// Чи це новий елемент
    /// </summary>
    public bool IsNew { get => Element?.IsNew ?? throw new NullReferenceException("Element is null"); }

    /// <summary>
    /// ІД елементу
    /// </summary>
    public UniqueID? UniqueID { get => Element?.UniqueID; }

    /// <summary>
    /// Назва         
    /// </summary>
    public string Caption { get => Element?.Caption ?? ""; }

    /// <summary>
    /// Функція зворотнього виклику для перевантаження списку
    /// </summary>
    public Action<UniqueID?>? CallBack_LoadRecords { get; set; } = null;

    /// <summary>
    /// Інформація про блокування
    /// </summary>
    protected LockControl LockInfo = LockControl.New();

    partial void Initialize()
    {

    }

    #region Abstract Function

    /// <summary>
    /// Побудова інтерфейсу
    /// </summary>
    protected virtual void BuildInterface() { }

    /// <summary>
    /// Присвоєння значень
    /// </summary>
    public abstract Task SetValue();

    /// <summary>
    /// Додаткова функція яка викликається із SetValue перед присвоєнням значення
    /// </summary>
    public virtual Task AssignValueStart() => Task.CompletedTask;

    /// <summary>
    /// Додаткова функція яка викликається із SetValue
    /// </summary>
    public abstract Task AssignValue();

    /// <summary>
    /// Додаткова функція яка викликається із SetValue після присвоєння значення.
    /// </summary>
    public virtual Task AssignValueEnd() => Task.CompletedTask;

    /// <summary>
    /// Фокус за стандартом
    /// </summary>
    public virtual void DefaultGrabFocus() { }

    /// <summary>
    /// Додаткова функція яка викликається перед зчитуванням значень
    /// </summary>
    public virtual void GetValueStart() { }

    /// <summary>
    /// Зчитування значень
    /// </summary>
    protected abstract void GetValue();

    /// <summary>
    /// Додаткова функція яка викликається після зчитування значень
    /// </summary>
    public virtual void GetValueEnd() { }

    /// <summary>
    /// Збереження
    /// </summary>
    protected abstract Task<bool> Save();

    #endregion
}