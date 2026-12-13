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
    /// Унікальний ідентифікатор
    /// </summary>
    public class UniqueID
    {
        /// <summary>
        /// Пустий вказівник
        /// </summary>
        public UniqueID() { }

        /// <summary>
        /// Унікальний ідентифікатор
        /// </summary>
        /// <param name="uGuid">Унікальний ідентифікатор</param>
        public UniqueID(Guid uGuid)
        {
            UGuid = uGuid;
        }

        /// <summary>
        /// Унікальний ідентифікатор
        /// </summary>
        /// <param name="uGuid">Унікальний ідентифікатор як object</param>
        public UniqueID(object? uGuid)
        {
            if (uGuid != null && uGuid != DBNull.Value && uGuid is Guid guid)
                UGuid = guid;
            else
                UGuid = Guid.Empty;
        }

        /// <summary>
        /// Унікальний ідентифікатор у формі тексту. Використовується Guid.Parse(uGuid).
        /// </summary>
        /// <param name="uGuid">Унікальний ідентифікатор</param>
        public UniqueID(string? uGuid)
        {
            if (!string.IsNullOrEmpty(uGuid) && Guid.TryParse(uGuid, out Guid result))
                UGuid = result;
            else
                UGuid = Guid.Empty;
        }

        /// <summary>
        /// Чи це пустий вказівник?
        /// </summary>
        /// <returns></returns>
        public bool IsEmpty() => UGuid == Guid.Empty;

        /// <summary>
        /// Опустошити, обнулити
        /// </summary>
        public void Clear() => UGuid = Guid.Empty;

        /// <summary>
        /// Згенерувати новий ідентифікатор
        /// </summary>
        public void New() => UGuid = Guid.CreateVersion7();

        /// <summary>
        /// Новий UniqueID
        /// </summary>
        public static UniqueID NewUnigueID() => new(Guid.CreateVersion7());

        /// <summary>
        /// Новий пустий
        /// </summary>
        public static UniqueID NewEmpty() => new(Guid.Empty);

        /// <summary>
        /// Пустий ідентифікатор
        /// </summary>
        public static Guid Empty { get; } = Guid.Empty;

        /// <summary>
        /// Унікальний ідентифікатор
        /// </summary>
        public Guid UGuid { get; private set; } = Guid.Empty;

        /// <summary>
        /// Порівняння
        /// </summary>
        public override bool Equals(object? obj) => obj != null && UGuid == ((UniqueID)obj).UGuid;

        public override int GetHashCode() => HashCode.Combine(UGuid);

        /// <summary>
        /// ToString
        /// </summary>
        public override string ToString() => UGuid.ToString();

        /// <summary>
        /// Функція формуває відбір для запиту в залежності чи пустий ідентифікатор чи ні.
        /// Якщо ідентифікатор пустий повертає IS NULL
        /// Якщо є ='{UGuid}'
        /// </summary>
        /// <returns>Текст запиту</returns>
        public string ToSqlWhere() => IsEmpty() ? "IS NULL" : $"='{UGuid}'";
    }
}