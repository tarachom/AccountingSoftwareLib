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
    /// Форма
    /// </summary>
    public class ConfigurationForms : ConfigurationObject
    {
        /// <summary>
        /// Форма
        /// </summary>
        public ConfigurationForms() { }

        /// <summary>
        /// Форма
        /// </summary>
        /// <param name="name">Назва</param>
        /// <param name="desc">Опис</param>
        /// <param name="type">Тип</param>
        public ConfigurationForms(string name, string fullname = "", string desc = "", TypeForms type = TypeForms.None)
        {
            Name = name;
            FullName = fullname;
            Desc = desc;
            Type = type;
        }

        /// <summary>
        /// Тип форми
        /// </summary>
        public TypeForms Type { get; set; } = TypeForms.None;

        /// <summary>
        /// Згенерований код для форми
        /// </summary>
        public string GeneratedCode { get; set; } = "";

        /// <summary>
        /// Форма модифікована
        /// </summary>
        public bool Modified { get; set; }

        /// <summary>
        /// Не зберігати форму в файл
        /// </summary>
        public bool NotSaveToFile { get; set; }

        /// <summary>
        /// Мова вихідного коду форми
        /// </summary>
        public TypeLang Lang { get; set; } = TypeLang.CSharp;

        /// <summary>
        /// Абстрактний клас форми 
        /// </summary>
        public bool Abstract { get; set; }

        #region Для форми елементу (Type == TypeForms.Element)

        /// <summary>
        /// Поля для форми елементу
        /// </summary>
        public Dictionary<string, ConfigurationFormsElementField> ElementFields { get; set; } = [];

        /// <summary>
        /// Табличні частини для форми елементу
        /// </summary>
        public Dictionary<string, ConfigurationFormsElementTablePart> ElementTableParts { get; set; } = [];

        /// <summary>
        /// Додати поле для форми елементу
        /// </summary>
        public void AppendElementField(ConfigurationFormsElementField field)
        {
            ElementFields.Add(field.Name, field);
        }

        /// <summary>
        /// Додати табличну частину для форми елементу
        /// </summary>
        public void AppendElementTablePart(ConfigurationFormsElementTablePart tablePart)
        {
            ElementTableParts.Add(tablePart.Name, tablePart);
        }

        #endregion

        #region Для форми списку (Type == TypeForms.List)

        public string TabularList { get; set; } = "";

        #endregion

        #region Для форми списку (Type == TypeForms.TablePart)

        public bool IncludeIconColumn { get; set; }

        #endregion

        /// <summary>
        /// Створення копії
        /// </summary>
        /// <returns></returns>
        public ConfigurationForms Copy()
        {
            ConfigurationForms newForms = new(Name, FullName, Desc, Type)
            {
                LatinName = this.LatinName,
                Lang = this.Lang,
                Abstract = this.Abstract,
                GeneratedCode = this.GeneratedCode,
                TabularList = this.TabularList,
                NotSaveToFile = this.NotSaveToFile,
                IncludeIconColumn = this.IncludeIconColumn
            };

            //Поля для форми елементу
            foreach (ConfigurationFormsElementField item in ElementFields.Values)
                newForms.AppendElementField(new(item.Name, item.Caption, item.Size, item.Height, item.SortNum, item.MultipleSelect, item.ReadOnly));

            //Табличні частини для форми елементу
            foreach (ConfigurationFormsElementTablePart item in ElementTableParts.Values)
                newForms.AppendElementTablePart(new(item.Name, item.Caption, item.Size, item.Height, item.SortNum));

            return newForms;
        }

        /// <summary>
        /// Типи форм
        /// </summary>
        public enum TypeForms
        {
            /// <summary>
            /// Неопреділено
            /// </summary>
            None = 1,

            /// <summary>
            /// Список
            /// </summary>
            List,

            /// <summary>
            /// Список мінімальний
            /// </summary>
            ListSmall,

            /// <summary>
            /// Елемент
            /// </summary>
            Element,

            /// <summary>
            /// Поля елементу
            /// </summary>
            ElementFields,

            /// <summary>
            /// Шаблон для полів елементу
            /// </summary>
            TemplateForElementFields,

            /// <summary>
            /// Швидкий вибір
            /// </summary>
            ListSmallSelect,

            /// <summary>
            /// Контрол вибору
            /// </summary>
            PointerControl,

            /// <summary>
            /// Контрол вибору для клітинки табличної частини
            /// </summary>
            PointerTablePartCell,

            /// <summary>
            /// Контрол вибору масиву
            /// </summary>
            MultiplePointerControl,

            /// <summary>
            /// Список з Деревом
            /// </summary>
            ListAndTree,

            /// <summary>
            /// Таблична частина
            /// </summary>
            TablePart,

            /// <summary>
            /// Спільні функції
            /// </summary>
            Function,

            /// <summary>
            /// Тригери
            /// </summary>
            Triggers,

            /// <summary>
            /// Тригери для табличних частин
            /// </summary>
            TriggersTablePart,

            /// <summary>
            /// Проведення документу
            /// </summary>
            SpendTheDocument,

            /// <summary>
            /// Звіт
            /// </summary>
            Report
        }

        public static Dictionary<string, string> TypeForms_Dict() => new()
        {
            { nameof(TypeForms.None), "Неопреділено" },
            { nameof(TypeForms.List), "Список" },
            { nameof(TypeForms.ListSmall), "Список мінімальний" },
            { nameof(TypeForms.Element), "Елемент" },
            { nameof(TypeForms.ElementFields), "Поля елементу" },
            { nameof(TypeForms.TemplateForElementFields), "Шаблон для полів елементу" },
            { nameof(TypeForms.ListSmallSelect), "Швидкий вибір" },
            { nameof(TypeForms.PointerControl), "Реквізит вибору" },
            { nameof(TypeForms.PointerTablePartCell), "Реквізит вибору таб. частини" },
            { nameof(TypeForms.MultiplePointerControl), "Реквізит вибору масиву" },
            { nameof(TypeForms.ListAndTree), "Список з деревом" },
            { nameof(TypeForms.TablePart), "Таблична частина" },
            { nameof(TypeForms.Function), "Спільні функції" },
            { nameof(TypeForms.Triggers), "Тригери" },
            { nameof(TypeForms.TriggersTablePart), "Тригери для таб. частин" },
            { nameof(TypeForms.SpendTheDocument), "Проведення документу" },
            { nameof(TypeForms.Report), "Звіт" }
        };

        public enum TypeLang
        {
            CSharp,
            Xml
        }

        public static Dictionary<string, string> TypeLang_Dict() => new()
        {
            { nameof(TypeLang.CSharp), "C#" },
            { nameof(TypeLang.Xml), "Xml" },
        };
    }
}