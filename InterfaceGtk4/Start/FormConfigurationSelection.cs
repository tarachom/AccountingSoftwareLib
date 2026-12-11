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
using AccountingSoftware;
using InterfaceGtkLib;

namespace InterfaceGtk4;

[GObject.Subclass<Window>]
public abstract partial class FormConfigurationSelection : Window
{
    Box? toolbarBox = null;
    ListBox listBox = ListBox.New();
    Button? buttonOpen = null;
    Button buttonConfigurator = Button.NewWithLabel("Конфігуратор");
    Spinner spinner = Spinner.New();

    partial void Initialize()
    {
        Title = "Вибір бази даних";
        Resizable = false;

        SetIconName("program_logo");

        Box vBox = Box.New(Orientation.Vertical, 0);
        vBox.MarginStart = vBox.MarginEnd = vBox.MarginTop = vBox.MarginBottom = 10;

        Toolbar(vBox);

        Box hBox = Box.New(Orientation.Horizontal, 0);
        vBox.Append(hBox);

        //Список
        {
            ScrolledWindow scroll = ScrolledWindow.New();
            scroll.SetPolicy(PolicyType.Automatic, PolicyType.Automatic);
            scroll.SetSizeRequest(500, 300);
            scroll.HasFrame = true;

            GestureClick gesture = GestureClick.New();
            gesture.OnPressed += (_, args) => { if (args.NPress >= 2) OnEdit(null, new EventArgs()); };

            EventControllerKey contr = EventControllerKey.New();
            contr.OnKeyReleased += (_, args) =>
            {
                if (args.Keyval == Gdk.Constants.KEY_KP_Enter || args.Keyval == Gdk.Constants.KEY_Return)
                {
                    if (TypeOpenForm == TypeForm.WorkingProgram)
                        OnOpen(null, new());
                    else if (TypeOpenForm == TypeForm.Configurator)
                        OnOpenConfigurator(null, new());
                }

            };

            listBox.SelectionMode = SelectionMode.Single;
            listBox.AddController(gesture);
            listBox.AddController(contr);
            //listBox.OnRowActivated += (_, args) => { };
            scroll.Child = listBox;

            hBox.Append(scroll);
        }

        //Кнопки
        {
            Box vBoxButton = Box.New(Orientation.Vertical, 0);
            vBoxButton.MarginStart = 5;
            hBox.Append(vBoxButton);

            //Відкрити
            if (TypeOpenForm == TypeForm.WorkingProgram)
            {
                buttonOpen = Button.NewWithLabel("Відкрити");
                buttonOpen.MarginBottom = 5;
                buttonOpen.OnClicked += OnOpen;

                vBoxButton.Append(buttonOpen);

                //Фокус для кнопки
                OnShow += (_, _) => buttonOpen.GrabFocus();
            }

            //Конфігуратор
            {
                buttonConfigurator.MarginBottom = 5;
                buttonConfigurator.OnClicked += OnOpenConfigurator;

                vBoxButton.Append(buttonConfigurator);

                if (TypeOpenForm == TypeForm.Configurator)
                    OnShow += (_, _) => buttonConfigurator.GrabFocus(); //Фокус для кнопки
            }

            //Spinner
            {
                Box hBoxSpinner = Box.New(Orientation.Horizontal, 0);
                hBoxSpinner.Vexpand = true;
                hBoxSpinner.Halign = Align.Center;
                vBoxButton.Append(hBoxSpinner);

                hBoxSpinner.Append(spinner);
            }
        }

        Child = vBox;

        LoadConfigurationParam();
        FillListBoxDataBase();
    }

    protected Kernel? ProgramKernel { get; set; } = null;
    protected Kernel? ConfiguratorKernel { get; set; } = null;

    #region Virtual Functions

    public abstract TypeForm TypeOpenForm { get; set; }
    public virtual Task<bool> OpenProgram(GlobalConfigurationParam globalConfigurationParam, ConfigurationParam? openConfigurationParam) => Task.FromResult(true);
    public virtual Task<bool> OpenConfigurator(GlobalConfigurationParam globalConfigurationParam, ConfigurationParam? openConfigurationParam) => Task.FromResult(true);

    #endregion

    void Toolbar(Box vBox)
    {
        toolbarBox = Box.New(Orientation.Horizontal, 0);
        toolbarBox.MarginBottom = 5;
        vBox.Append(toolbarBox);

        {
            Button button = Button.New();
            button.Child = Image.NewFromPaintable(Icon.ForMenu.New);
            button.MarginEnd = 5;
            button.TooltipText = "Додати";
            button.OnClicked += OnAdd;
            toolbarBox.Append(button);
        }

        {
            Button button = Button.New();
            button.Child = Image.NewFromPaintable(Icon.ForMenu.Edit);
            button.MarginEnd = 5;
            button.TooltipText = "Редагувати";
            button.OnClicked += OnEdit;
            toolbarBox.Append(button);
        }

        {
            Button button = Button.New();
            button.Child = Image.NewFromPaintable(Icon.ForMenu.Copy);
            button.MarginEnd = 5;
            button.TooltipText = "Копіювати";
            button.OnClicked += OnCopy;
            toolbarBox.Append(button);
        }

        {
            Button button = Button.New();
            button.Child = Image.NewFromPaintable(Icon.ForMenu.Delete);
            button.MarginEnd = 5;
            button.TooltipText = "Видалити";
            button.OnClicked += OnDelete;
            toolbarBox.Append(button);
        }
    }

    static void LoadConfigurationParam()
    {
        ConfigurationParamCollection.PathToXML = Path.Combine(AppContext.BaseDirectory, "ConfigurationParam.xml");
        ConfigurationParamCollection.LoadConfigurationParamFromXML(ConfigurationParamCollection.PathToXML);
    }

    void FillListBoxDataBase(string? selectConfKey = null)
    {
        //Очистка
        FunctionForListBox.RemoveAll(listBox);

        //Заповнення списку
        foreach (ConfigurationParam itemConfigurationParam in ConfigurationParamCollection.ListConfigurationParam!)
        {
            Label label = Label.New(itemConfigurationParam.ToString());
            label.Halign = Align.Start;

            ListBoxRow row = ListBoxRow.New();
            row.Name = itemConfigurationParam.ConfigurationKey;
            row.Child = label;
            listBox.Append(row);

            if (!string.IsNullOrEmpty(selectConfKey))
            {
                if (itemConfigurationParam.ConfigurationKey == selectConfKey)
                    listBox.SelectRow(row);
            }
            else if (itemConfigurationParam.Select)
                listBox.SelectRow(row);
        }

        //Виділення першого елементу в списку
        {
            Widget? child = listBox.GetFirstChild();
            if (child != null && listBox.GetSelectedRow() == null)
                listBox.SelectRow((ListBoxRow)child);
        }
    }

    void CallBackUpdate(ConfigurationParam itemConfigurationParam)
    {
        ConfigurationParamCollection.UpdateConfigurationParam(itemConfigurationParam);
        ConfigurationParamCollection.SaveConfigurationParamFromXML(ConfigurationParamCollection.PathToXML);

        FillListBoxDataBase(itemConfigurationParam.ConfigurationKey);
    }

    async void OnOpen(Button? button, EventArgs args)
    {
        if (ProgramKernel == null) return;

        SensitiveWidgets(false);

        ListBoxRow? selectedRow = listBox.GetSelectedRow();
        if (selectedRow != null)
        {
            ConfigurationParam? OpenConfigurationParam = ConfigurationParamCollection.GetConfigurationParam(selectedRow.GetName());
            if (OpenConfigurationParam != null)
            {
                ConfigurationParamCollection.SelectConfigurationParam(selectedRow.GetName());
                ConfigurationParamCollection.SaveConfigurationParamFromXML(ConfigurationParamCollection.PathToXML);

                string pathToConfXML = Path.Combine(AppContext.BaseDirectory, "Confa.xml");

                bool result = await ProgramKernel.Open(pathToConfXML,
                    OpenConfigurationParam.DataBaseServer,
                    OpenConfigurationParam.DataBaseLogin,
                    OpenConfigurationParam.DataBasePassword,
                    OpenConfigurationParam.DataBasePort,
                    OpenConfigurationParam.DataBaseBaseName
                );

                if (result)
                {
                    if (await CheckSystemTables(ProgramKernel)) //Перевірка наявності системних таблиць
                    {
                        FormLogIn window = FormLogIn.New();
                        window.Application = Application;
                        window.Modal = true;
                        window.TypeOpenForm = TypeForm.WorkingProgram;
                        window.ProgramKernel = ProgramKernel;
                        window.TransientFor = this;
                        window.CallBack_ResponseOk = async () =>
                        {
                            if (await OpenProgram(ConfigurationParamCollection.GlobalParam, ConfigurationParamCollection.GetConfigurationParam(selectedRow.GetName())))
                                this.Close();
                        };
                        window.CallBack_ResponseCancel = ProgramKernel.Close;

                        await window.SetValue();
                        window.Show();
                    }
                }
                else
                    await Message.Info(this, "Помилка", ProgramKernel.Exception?.Message);
            }
        }

        SensitiveWidgets(true);
    }

    async void OnOpenConfigurator(Button? button, EventArgs args)
    {
        if (ConfiguratorKernel == null) return;

        SensitiveWidgets(false);

        ListBoxRow? selectedRow = listBox.GetSelectedRow();
        if (selectedRow != null)
        {
            ConfigurationParam? OpenConfigurationParam = ConfigurationParamCollection.GetConfigurationParam(selectedRow.GetName());
            if (OpenConfigurationParam != null)
            {
                ConfigurationParamCollection.SelectConfigurationParam(selectedRow.GetName());
                ConfigurationParamCollection.SaveConfigurationParamFromXML(ConfigurationParamCollection.PathToXML);

                string pathToConfXML = Path.Combine(AppContext.BaseDirectory, "Confa.xml");

                bool result = await ConfiguratorKernel.Open(pathToConfXML,
                    OpenConfigurationParam.DataBaseServer,
                    OpenConfigurationParam.DataBaseLogin,
                    OpenConfigurationParam.DataBasePassword,
                    OpenConfigurationParam.DataBasePort,
                    OpenConfigurationParam.DataBaseBaseName
                );

                if (result)
                {
                    //Перевірка і створення системних таблиць
                    await ConfiguratorKernel.DataBase.CreateSpecialTables();

                    FormLogIn window = FormLogIn.New();
                    window.Application = Application;
                    window.Modal = true;
                    window.TypeOpenForm = TypeForm.Configurator;
                    window.ProgramKernel = ConfiguratorKernel;
                    window.TransientFor = this;
                    window.CallBack_ResponseOk = async () =>
                    {
                        if (await OpenConfigurator(ConfigurationParamCollection.GlobalParam, ConfigurationParamCollection.GetConfigurationParam(selectedRow.GetName())))
                            this.Close();
                    };
                    window.CallBack_ResponseCancel = ConfiguratorKernel.Close;

                    await window.SetValue();
                    window.Show();
                }
                else
                    await Message.Info(this, "Помилка", ConfiguratorKernel.Exception?.Message);
            }
        }

        SensitiveWidgets(true);
    }

    /// <summary>
    /// Перевірка наявності системних таблиць
    /// </summary>
    /// <param name="kernel">Ядро</param>
    /// <returns>true якщо всі перевірки пройдено</returns>
    async Task<bool> CheckSystemTables(Kernel kernel)
    {
        string help = "\n\nПотрібно відкрити Конфігуратор і зберегти конфігурацію - " +
        "(Меню: Конфігурація/Зберегти конфігурацію - дальше Збереження змін. Крок 1, Збереження змін. Крок 2)";

        if (!await kernel.DataBase.IfExistsTable(SpecialTables.Constants))
        {
            await Message.Info(this, "Помилка", $"Відсутня таблиця tab_constants.{help}");
            return false;
        }

        //Список системних таблиць
        List<string> specialTable = await kernel.DataBase.GetSpecialTableList();

        foreach (string table in SpecialTables.SpecialTablesList)
            if (!specialTable.Contains(SpecialTables.Users))
            {
                await Message.Info(this, "Помилка", $"Відсутня системна таблиця {table}.{help}");
                return false;
            }

        return true;
    }

    void SensitiveWidgets(bool value)
    {
        spinner.Spinning = !value;
        toolbarBox?.Sensitive = value;
        listBox.Sensitive = value;
        buttonOpen?.Sensitive = value;
        buttonConfigurator.Sensitive = value;
    }

    void OnAdd(Button button, EventArgs args)
    {
        ConfigurationParam itemConfigurationParam = ConfigurationParam.New();
        ConfigurationParamCollection.ListConfigurationParam?.Add(itemConfigurationParam);

        ConfigurationParamCollection.SaveConfigurationParamFromXML(ConfigurationParamCollection.PathToXML);
        FillListBoxDataBase(itemConfigurationParam.ConfigurationKey);
    }

    void OnCopy(Button button, EventArgs args)
    {
        ListBoxRow? selectedRow = listBox.GetSelectedRow();
        if (selectedRow != null && selectedRow.Name != null)
        {
            ConfigurationParam? itemConfigurationParam = ConfigurationParamCollection.GetConfigurationParam(selectedRow.Name);
            if (itemConfigurationParam != null)
            {
                ConfigurationParam copyConfigurationParam = itemConfigurationParam.Clone();
                ConfigurationParamCollection.ListConfigurationParam?.Add(copyConfigurationParam);

                ConfigurationParamCollection.SaveConfigurationParamFromXML(ConfigurationParamCollection.PathToXML);
                FillListBoxDataBase(itemConfigurationParam.ConfigurationKey);
            }
        }
    }

    async void OnDelete(Button button, EventArgs args)
    {
        ListBoxRow? selectedRow = listBox.GetSelectedRow();
        if (selectedRow != null && selectedRow.Name != null)
            if (await Message.Request(this, "Видалити?", "Видалити підключення до бази даних?") == Message.YesNo.Yes)
            {
                if (ConfigurationParamCollection.RemoveConfigurationParam(selectedRow.Name))
                {
                    ConfigurationParamCollection.SaveConfigurationParamFromXML(ConfigurationParamCollection.PathToXML);
                    FillListBoxDataBase();
                }
            }
    }

    void OnEdit(Button? button, EventArgs args)
    {
        ListBoxRow? selectedRow = listBox.GetSelectedRow();
        if (selectedRow != null && selectedRow.Name != null)
        {
            FormConfigurationSelectionParam window = FormConfigurationSelectionParam.New();
            window.Application = Application;
            window.TransientFor = this;
            window.Modal = true;
            window.OpenConfigurationParam = ConfigurationParamCollection.GetConfigurationParam(selectedRow.Name);
            window.CallBackUpdate = CallBackUpdate;

            window.SetValue();
            window.Show();
        }
    }
}