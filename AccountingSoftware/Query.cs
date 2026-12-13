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
    /// Конструктор SELECT запиту
    /// </summary>
    /// <param name="table">Таблиця</param>
    public class Query(string table)
    {
        private static int ParamGuidState { get; set; }

        /// <summary>
        /// Функція повертає номер параметру.
        /// Використовується для створення псевдоніму параметрів відбору.
        /// </summary>
        /// <returns></returns>
        public static string GetParamGuid()
        {
            if (ParamGuidState == 0 || ParamGuidState >= int.MaxValue - 1) ParamGuidState = 1;
            return "p" + ParamGuidState++.ToString();
        }

        /// <summary>
        /// Назва таблиці
        /// </summary>
        public string Table { get; set; } = table;

        /// <summary>
        /// Назва тимчасової таблиці сформована функцією CreateTempTableName()
        /// </summary>
        public string TempTable { get; private set; } = "";

        /// <summary>
        /// Використовувати тимчасову таблицю
        /// </summary>
        public bool UseTempTable { get; set; } = false;

        /// <summary>
        /// Створити назву тимчасової таблиці
        /// </summary>
        public string CreateTempTableName()
        {
            UseTempTable = true;
            TempTable = "tmp_" + Guid.CreateVersion7().ToString().Replace("-", "");

            return TempTable;
        }

        #region Для ієрархічного довідника

        /// <summary>
        /// Поле Родич для ієрархічного довідника
        /// </summary>
        public string ParentField { get; set; } = "";

        /// <summary>
        /// Значення поля ParentField для самого верхнього рівня
        /// </summary>
        public UniqueID? ParentUid { get; set; } = null;

        /// <summary>
        /// Поле ЦеПапка для ієрархічного довідника
        /// </summary>
        public string IsFolderField { get; set; } = "";

        /// <summary>
        /// Вибрати дані як плоский список для ієрархічного довідника, без рекурсії
        /// </summary>
        public bool FlatList { get; set; }

        /// <summary>
        /// Зворотня рекурсія - знизу вверх.
        /// Стандартно зверху вниз.
        /// </summary>
        public bool Reverse { get; set; } = false;

        #endregion

        /// <summary>
        /// Які поля вибирати
        /// </summary>
        public List<string> Field { get; set; } = [];

        /// <summary>
        /// Поля із псевдонімами
        /// </summary>
        public List<ValueName<string>> FieldAndAlias { get; set; } = [];

        /// <summary>
        /// Спеціальні поля з автоматичною конкатенацією масиву внутрішніх полів в одне поле
        /// Використовується для вибірки щоб вибирати представлення для елементів довідників чи документів
        /// </summary>
        public List<ValueName<string[]>> SpecialСoncatFields { get; set; } = [];

        /// <summary>
        /// Таблиці які потрібно приєднати
        /// </summary>
        public List<Join> Joins { get; set; } = [];

        /// <summary>
        /// Умови.
        /// 1. Назва поля
        /// 2. Тип порівняння
        /// 3. Значення
        /// 4. Тип порівняння з наступним блоком (по замовчуванню AND)
        /// Example: Name EQ "Test" AND (Name = "Test" AND ... )
        /// </summary>
        public List<Where> Where { get; set; } = [];

        /// <summary>
        /// Функції які накладаються на поля. 
        /// Функція привязується по назві поля
        /// </summary>
        public List<SqlFunc> SqlFunc { get; set; } = [];

        /// <summary>
        /// Сортування. 
        /// Назва поля, тип сортування
        /// Name ASC, Code Desc
        /// </summary>
        public Dictionary<string, SelectOrder> Order { get; set; } = [];

        /// <summary>
        /// Обмеження вибірки
        /// </summary>
        public long? Limit { get; set; } = null;

        /// <summary>
        /// Пропустити задану кількість записів
        /// </summary>
        public long? Offset { get; set; } = null;

        /// <summary>
        /// Збирає запит
        /// </summary>
        /// <returns>Повертає запит</returns>
        public string Construct()
        {
            string query = "";

            if (UseTempTable && !string.IsNullOrEmpty(TempTable))
                query = "CREATE TEMP TABLE " + TempTable + " AS \n(";

            query += "SELECT " + (Joins.Count > 0 ? Table + "." : "") + "uid";

            if (Field.Count > 0)
            {
                //Оригінальні поля
                foreach (string field in Field)
                {
                    string fullFieldName = (Joins.Count > 0 ? Table + "." : "") + field;

                    if (SqlFunc.Count != 0)
                    {
                        var funcAll = SqlFunc.FindAll(x => x.ForField == field);
                        foreach (SqlFunc func in funcAll)
                            fullFieldName = func.Construct(fullFieldName);

                        if (funcAll.Count > 0)
                            fullFieldName += " AS " + field;
                    }

                    query += ", " + fullFieldName;
                }
            }

            if (FieldAndAlias.Count > 0)
            {
                query += "\n";

                //Поля з псевдонімами
                foreach (ValueName<string> field in FieldAndAlias)
                    query += ", " + field.Value + " AS " + field.Name;
            }

            if (SpecialСoncatFields.Count > 0)
            {
                query += "\n";

                //Спеціальні поля з автоматичною конкатенацією масиву внутрішніх полів в одне поле
                foreach (ValueName<string[]> field in SpecialСoncatFields)
                    if (field.Value != null)
                    {
                        string[] innerFields = [.. field.Value];

                        if (Joins.Count > 0)
                            for (int i = 0; i < innerFields.Length; i++)
                                innerFields[i] = $"{Table}.{innerFields[i]}";

                        query += ", " + innerFields.Length switch
                        {
                            1 => innerFields[0],
                            > 1 => $"concat_ws (', ', " + string.Join(", ", innerFields) + ")",
                            _ => "'#'"
                        } + " AS " + field.Name;
                    }
            }

            query += "\nFROM " + Table;

            if (Joins.Count > 0)
            {
                foreach (Join join in Joins)
                {
                    query += "\n";

                    if (join.JoinType == JoinType.LEFT)
                        query += "LEFT ";
                    else if (join.JoinType == JoinType.RIGHT)
                        query += "RIGHT ";
                    else if (join.JoinType == JoinType.INNER)
                        query += "INNER ";

                    //Псевдонім таблиці sql код
                    string aliasTableQueryPart = string.IsNullOrEmpty(join.JoinTableAlias) ? "" : $" AS {join.JoinTableAlias}";

                    //Псевдонім або назва таблиці
                    string aliasTable = string.IsNullOrEmpty(join.JoinTableAlias) ? join.JoinTable : join.JoinTableAlias;

                    query += $"JOIN {join.JoinTable}{aliasTableQueryPart} ON {join.ParentTable}.{join.JoinField} = {aliasTable}.{join.ParentField}";
                }
            }

            if (Where.Count > 0)
            {
                int count = 0;
                string? group = null;

                query += "\nWHERE";

                foreach (Where field in Where)
                {
                    count++;

                    //Якщо група була відкрита і змінилася тоді закриваємо
                    if (group != null && group != field.Group)
                    {
                        group = null;
                        query += " )";
                    }

                    if (count > 1)
                    {
                        //Стандартно відбори об'єднуються AND
                        query += " " + (field.ComparisonPreceding != Comparison.Empty ? field.ComparisonPreceding : Comparison.AND);
                    }

                    //Якщо група задана та Раніше група не була відкрита, тоді відкриваємо
                    if (!string.IsNullOrEmpty(field.Group) && group == null)
                    {
                        group = field.Group;
                        query += " (";
                    }

                    //FuncToField && FuncToField_Param1
                    if (!string.IsNullOrEmpty(field.FuncToField))
                    {
                        query += " " + field.FuncToField + "(" + (Joins.Count > 0 ? Table + "." : "") + field.Name;

                        if (!string.IsNullOrEmpty(field.FuncToField_Param1))
                            query += ", " + field.FuncToField_Param1;

                        query += ")";
                    }
                    else
                        query += " " + (Joins.Count > 0 ? Table + "." : "") + field.Name;

                    switch (field.Comparison)
                    {
                        case Comparison.EQ:
                            {
                                query += " = " + (field.UsingSQLToValue ? field.Value : "@" + field.Alias);
                                break;
                            }

                        case Comparison.IN:
                        case Comparison.NOT_IN:
                            {
                                query += (field.Comparison == Comparison.NOT_IN ? " NOT" : "") +
                                    " IN (" + (field.UsingSQLToValue ? field.Value : "@" + field.Alias) + ")";
                                break;
                            }

                        case Comparison.NOT:
                            {
                                query += " != " + (field.UsingSQLToValue ? field.Value : "@" + field.Alias);
                                break;
                            }

                        case Comparison.ISNULL:
                            {
                                if (field.UsingSQLToValue)
                                    query += " IS NULL";
                                else
                                    throw new Exception("For ISNULL set UsingSQLToValue = true");
                                break;
                            }
                        case Comparison.NOTNULL:
                            {
                                if (field.UsingSQLToValue)
                                    query += " IS NOT NULL";
                                else
                                    throw new Exception("For NOTNULL set UsingSQLToValue = true");
                                break;
                            }
                        case Comparison.BETWEEN:
                            {
                                if (field.UsingSQLToValue)
                                    query += " BETWEEN " + field.Value;
                                else
                                    throw new Exception("For BETWEEN set UsingSQLToValue = true");
                                break;
                            }
                        case Comparison.LIKE:
                            {
                                query += " LIKE " + (field.UsingSQLToValue ? field.Value : "@" + field.Alias);
                                break;
                            }
                        //case Comparison.QT:
                        case Comparison.GT:
                            {
                                query += " > " + (field.UsingSQLToValue ? field.Value : "@" + field.Alias);
                                break;
                            }
                        case Comparison.LT:
                            {
                                query += " < " + (field.UsingSQLToValue ? field.Value : "@" + field.Alias);
                                break;
                            }
                        //case Comparison.QT_EQ:
                        //case Comparison.GT_EQ:
                        case Comparison.GE:
                            {
                                query += " >= " + (field.UsingSQLToValue ? field.Value : "@" + field.Alias);
                                break;
                            }
                        //case Comparison.LT_EQ:
                        case Comparison.LE:
                            {
                                query += " <= " + (field.UsingSQLToValue ? field.Value : "@" + field.Alias);
                                break;
                            }
                        case Comparison.Empty:
                            {
                                if (field.UsingSQLToValue)
                                    query += " " + field.Value;
                                else
                                    throw new Exception("For Comparison.Empty set UsingSQLToValue = true");
                                break;
                            }

                        default:
                            {
                                query += " " + field.Comparison + " " + (field.UsingSQLToValue ? field.Value : "@" + field.Alias);
                                break;
                            }
                    }
                }

                if (group != null)
                {
                    group = null;
                    query += " )";
                }
            }

            if (Order.Count > 0)
            {
                int count = 0;
                query += "\nORDER BY ";

                foreach (KeyValuePair<string, SelectOrder> field in Order)
                {
                    query += (count > 0 ? ", " : "") + field.Key + " " + field.Value;
                    count++;
                }
            }

            if (Limit != null && Limit >= 0)
                query += "\nLIMIT " + Limit.ToString();

            if (Offset != null && Offset >= 0)
                query += "\nOFFSET " + Offset.ToString();

            return query;
        }

        /// <summary>
        /// Функція конструює запит для ієрархічної вибірки
        /// </summary>
        public string ConstructHierarchical()
        {
            string query = "";

            //Внутрішня функція для очистки
            void Clear() => FieldAndAlias.RemoveAll((x) => x.Name == "parent" || x.Name == "level" || x.Name == "isfolder");

            //Очистка
            Clear();

            //Додаткове поле Родич
            FieldAndAlias.Add(new($"{Table}.{ParentField}", "parent"));

            //Додаткове поле Рівень
            FieldAndAlias.Add(new("1", "level"));

            //Додаткове поле ЦеПапка
            FieldAndAlias.Add(new(string.IsNullOrEmpty(IsFolderField) ? "false" : $"{Table}.{IsFolderField}", "isfolder"));

            //Для плоского списку
            if (FlatList)
            {
                query = Construct();
            }
            //Для ієрархічного списку
            else
            {
                string queryFirst = "";
                string queryRecursive = "";

                ///////////////////
                // Перша частина //
                ///////////////////

                //Відбір по родичу
                {
                    //Залежить від реверсу. 
                    //Стандарно - зверху вниз працює відбір по полю родич (ParentField)
                    //Знизу вверх - відбір по uid
                    Where whereEmpty = new(Reverse switch { false => ParentField, true => "uid" }, Comparison.EQ, $"'{(ParentUid ?? new()).UGuid}'", true);

                    Where.Add(whereEmpty);
                    queryFirst = Construct();
                    Where.Remove(whereEmpty);
                }

                ///////////////////
                // Друга частина //
                ///////////////////

                //Очистка
                Clear();

                //Додаткове поле Родич
                FieldAndAlias.Add(new($"{Table}.{ParentField}", "parent"));

                //Наступний рівень
                FieldAndAlias.Add(new("r.level + 1", "level"));

                //Додаткове поле ЦеПапка
                FieldAndAlias.Add(new(string.IsNullOrEmpty(IsFolderField) ? "false" : $"{Table}.{IsFolderField}", "isfolder"));

                //Приєднання рекурсії
                {
                    //Залежить від реверсу
                    Join join = Reverse switch
                    {
                        //Стандарно - зверху вниз
                        false => new("r", ParentField, Table, "", JoinType.INNER),

                        //Знизу вверх
                        true => new("r", "uid", Table, "", JoinType.INNER) { ParentField = "parent" }
                    };

                    Joins.Add(join);
                    queryRecursive = Construct();
                    Joins.Remove(join);
                }

                query = @$"
WITH RECURSIVE r AS
(

({queryFirst})

UNION ALL

({queryRecursive})

) SELECT * FROM r ORDER BY level";
                // Вибірка і так посортована по level бо partFirst видасть level=1, а partRecursive level+1
                // але вихідна вибірка додатково сортується по level
            }

            //Очистка
            Clear();

            return query;
        }

        /// <summary>
        /// Очистка колекцій
        /// </summary>
        public void Clear()
        {
            FieldAndAlias = [];
            Joins = [];
            Where = [];
            Order = [];

            ParamGuidState = 0;
        }
    }

    /// <summary>
    /// Умови відбору
    /// </summary>
    public class Where
    {
        /// <summary>
        /// Умова відбору
        /// </summary>
        /// <param name="name">Назва поля</param>
        /// <param name="comparison">Тип порівняння</param>
        /// <param name="value">Значення поля</param>
        /// <param name="usingSQLToValue">Використання запиту SQL в якості значення поля</param>
        /// <param name="comparisonNext">Звязок між блоками відборів</param>
        public Where(string name, Comparison comparison, object? value, bool usingSQLToValue = false)
        {
            ComparisonPreceding = Comparison.Empty;
            Name = name;
            Comparison = comparison;
            Value = value ?? new();
            UsingSQLToValue = usingSQLToValue;

            Init();
        }

        /// <summary>
        /// Умова відбору
        /// </summary>
        /// <param name="comparisonPreceding">Звязок між блоками відборів</param>
        /// <param name="name">Назва поля</param>
        /// <param name="comparison">Тип порівняння</param>
        /// <param name="value">Значення поля</param>
        /// <param name="usingSQLToValue">Використання запиту SQL в якості значення поля</param>
        public Where(Comparison comparisonPreceding, string name, Comparison comparison, object? value, bool usingSQLToValue = false)
        {
            ComparisonPreceding = comparisonPreceding;
            Name = name;
            Comparison = comparison;
            Value = value ?? new();
            UsingSQLToValue = usingSQLToValue;

            Init();
        }

        private void Init()
        {
            Alias = Name + "_" + Query.GetParamGuid();
        }

        /// <summary>
        /// Назва поля
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Псевдонім
        /// </summary>
        public string Alias { get; private set; } = "";

        /// <summary>
        /// Значення поля
        /// </summary>
        public object Value { get; set; } = new();

        /// <summary>
        /// Тип порівняння
        /// </summary>
        public Comparison Comparison { get; set; }

        /// <summary>
        /// Звязок між блоками відборів
        /// </summary>
        public Comparison ComparisonPreceding { get; set; }

        /// <summary>
        /// Використання запиту SQL в якості значення поля
        /// </summary>
        public bool UsingSQLToValue { get; set; }

        /// <summary>
        /// Функція для поля
        /// </summary>
        public string FuncToField { get; set; } = "";

        /// <summary>
        /// Перший параметр для функції
        /// </summary>
        public string FuncToField_Param1 { get; set; } = "";

        /// <summary>
        /// Група для об'єднання відборів
        /// </summary>
        public string? Group { get; set; } = null;
    }

    /// <summary>
    /// Приєднання таблиці
    /// </summary>
    public class Join
    {
        /// <summary>
        /// Приєднання таблиці
        /// </summary>
        /// <param name="joinTable">Таблиця яку треба приєднати</param>
        /// <param name="joinField">Поле з основної таблиці (ParentTable) із ключами</param>
        /// <param name="parentTable">Основна таблиця</param>
        /// <param name="joinType">Тип приєднання</param>
        /// <param name="joinTableAlias">Псевдонім для таблиці яку треба приєднати</param>
        public Join(string joinTable, string joinField, string parentTable, string joinTableAlias = "", JoinType joinType = JoinType.LEFT)
        {
            JoinTable = joinTable;
            JoinField = joinField;
            ParentTable = parentTable;
            JoinTableAlias = joinTableAlias;
            JoinType = joinType;
        }

        /// <summary>
        /// Таблиця яку треба приєднати.
        /// </summary>
        public string JoinTable { get; set; } = "";

        /// <summary>
        /// Псевдонім
        /// </summary>
        public string JoinTableAlias { get; set; } = "";

        /// <summary>
        /// Поле з основної таблиці (ParentTable) із ключами
        /// </summary>
        public string JoinField { get; set; } = "";

        /// <summary>
        /// Основна таблиця
        /// </summary>
        public string ParentTable { get; set; } = "";

        /// <summary>
        /// Поле з основної таблиці.
        /// Стандартно воно завжди uid
        /// </summary>
        public string ParentField { get; set; } = "uid";

        /// <summary>
        /// Тип приєднання
        /// </summary>
        public JoinType JoinType { get; set; } = JoinType.LEFT;
    }

    /// <summary>
    /// Sql функція для полів
    /// </summary>
    public class SqlFunc(string forField, string funcName, List<string>? funcParams = null)
    {
        /// <summary>
        /// Назва поля
        /// </summary>
        public string ForField { get; set; } = forField;

        /// <summary>
        /// Назва функції
        /// </summary>
        public string FuncName { get; set; } = funcName;

        /// <summary>
        /// Колекція параметрів
        /// </summary>
        public List<string>? FuncParams { get; private set; } = funcParams;

        /// <summary>
        /// Формування запиту із параметрів
        /// </summary>
        /// <param name="field">Назва поля</param>
        /// <returns>SQL запит</returns>
        public string Construct(string field)
        {
            return FuncName + "(" + field + (FuncParams != null && FuncParams.Count > 0 ? ", " + string.Join(", ", FuncParams) : "") + ")";
        }
    }

    /// <summary>
    /// Тип приєднання
    /// </summary>
    public enum JoinType
    {
        LEFT,
        INNER,
        RIGHT
    }

    /// <summary>
    /// Тип порівняння
    /// </summary>
    public enum Comparison
    {
        /// <summary>
        /// И
        /// </summary>
        AND,

        /// <summary>
        /// ИЛИ
        /// </summary>
        OR,

        /// <summary>
        /// НЕ
        /// </summary>
        NOT,

        /// <summary>
        /// НЕ В Списку
        /// </summary>
        NOT_IN,

        /// <summary>
        /// В списку
        /// </summary>
        IN,

        /// <summary>
        /// Рівне (Equal)
        /// </summary>
        EQ,

        /// <summary>
        /// Більше
        /// </summary>
        //[Obsolete("Не використовувати через орфографічну помилку. Правильно буде GT (Greater Than)")]
        //QT,

        /// <summary>
        /// Більше
        /// </summary>
        GT,

        /// <summary>
        /// Менше
        /// </summary>
        LT,

        /// <summary>
        /// Більше або рівне
        /// </summary>
        //[Obsolete("Не використовувати через орфографічну помилку. Правильно буде GT_EQ або GE (Greater Than or Equal)")]
        //QT_EQ,

        /// <summary>
        /// Більше або рівне. 
        /// Не бажано використовувати, правильно буде GE
        /// </summary>
        //GT_EQ,

        /// <summary>
        /// Більше або рівне (Greater Than or Equal to) 
        /// </summary>
        GE,

        /// <summary>
        /// Менше або рівне.
        /// Не бажано використовувати, правильно буде LE
        /// </summary>
        //LT_EQ,

        /// <summary>
        /// Менше або рівне (Less Than or Equal to)
        /// </summary>
        LE,

        /// <summary>
        /// Тільки для UsingSQLToValue = true
        /// </summary>
        ISNULL,

        /// <summary>
        /// Тільки для UsingSQLToValue = true
        /// </summary>
        NOTNULL,

        /// <summary>
        /// a більше рівне x AND a менше рівне y
        /// </summary>
        BETWEEN,

        /// <summary>
        /// Пустий
        /// </summary>
        Empty,

        /// <summary>
        /// Схожий
        /// </summary>
        LIKE
    }

    /// <summary>
    /// Сортування
    /// </summary>
    public enum SelectOrder
    {
        ASC,
        DESC
    }
}