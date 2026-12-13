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

namespace AccountingSoftware
{
    /// <summary>
    /// Вказівник
    /// 
    /// Основа для класів:
    ///     DirectoryPointer
    ///     DocumentPointer
    /// </summary>
    public abstract class Pointer(Kernel kernel, string table, string pointerType)
    {
        /// <summary>
        /// Повна назва типу як задано в конфігураторі
        /// </summary>
        public string PointerType { get; private set; } = pointerType;

        /// <summary>
        /// Ядро
        /// </summary>
        protected Kernel Kernel { get; set; } = kernel;

        /// <summary>
        /// Таблиця
        /// </summary>
        public string Table { get; protected set; } = table;

        /// <summary>
        /// Унікальний ідентифікатор запису
        /// </summary>
        public UniqueID UniqueID { get; protected set; } = new();

        /// <summary>
        /// Поля які були додатково прочитані з бази даних
        /// </summary>
        public Dictionary<string, object> Fields { get; protected set; } = [];

        /// <summary>
        /// Назва, представлення
        /// </summary>
        public string Name { get; set; } = "";

        protected void Init(UniqueID uid) => Init(uid, null, null);
        protected void Init(UniqueID uid, Dictionary<string, object>? fields) => Init(uid, fields, null);
        protected void Init(UniqueID uid, string? name) => Init(uid, null, name);
        protected void Init(UniqueID uid, Dictionary<string, object>? fields, string? name)
        {
            UniqueID = uid;
            Fields = fields ?? [];
            Name = name ?? "";
        }

        /// <summary>
        /// Очищення
        /// </summary>
        public void Clear() => Init(new UniqueID());

        /// <summary>
        /// Чи це пустий ідентифікатор
        /// </summary>
        public bool IsEmpty() => UniqueID.IsEmpty();

        /// <summary>
        /// Отримати ідентифікатор
        /// </summary>
        public Guid GetPointer() => UniqueID.UGuid;

        /// <summary>
        /// Для композитного типу даних
        /// </summary>
        public virtual UuidAndText GetBasis() => new(UniqueID, PointerType);

        /// <summary>
        /// Переоприділення базової функції
        /// </summary>
        /// <returns>Ідентифікатор у вигляді тексту</returns>
        public override string ToString() => $"{{\"uid\": \"{UniqueID}\", \"name\": \"{Name}\"}}";

        /// <summary>
        /// Див UniqueID.ToSqlWhere()
        /// </summary>
        public string ToSqlWhere() => UniqueID.ToSqlWhere();

        public override int GetHashCode() => HashCode.Combine(UniqueID.UGuid);

        public override bool Equals(object? obj) => obj != null && UniqueID.UGuid == ((Pointer)obj).UniqueID.UGuid;
    }
}