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
    /// Базові константи для документів
    /// </summary>
    public class DocumentConst
    {
        /// <summary>
        /// Помітка на видалення true|false
        /// </summary>
        public const string DELETION_LABEL = "deletion_label"; /* Помітка на видалення true|false */

        /// <summary>
        /// Проведений true|false
        /// </summary>
        public const string SPEND = "spend"; /* Проведений true|false */

        /// <summary>
        /// Дата проведення DateTime
        /// </summary>
        public const string SPEND_DATE = "spend_date"; /* Дата проведення DateTime */
    }
}