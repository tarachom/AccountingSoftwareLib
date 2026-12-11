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
using Gio;
using AccountingSoftware;
using InterfaceGtkLib;

namespace InterfaceGtk4;

[GObject.Subclass<Window>]
public abstract partial class FormGeneral : Window
{
    protected Statusbar StatusBar = Statusbar.New();
    protected HeaderBar HeaderBar = HeaderBar.New();
    public Button ButtonMessage { get; private set; } = Button.New();

    partial void Initialize()
    {
        SetDefaultSize(1200, 900);
        SetIconName("logo");
        Maximized = true;

        //HeaderBar
        {
            HeaderBar.ShowTitleButtons = true;
            HeaderBar.DecorationLayout = "icon:minimize,maximize,close";
            SetTitlebar(HeaderBar);

            //Назва
            {
                Box box = Box.New(Orientation.Vertical, 0);
                box.Valign = box.Halign = Align.Center;
                Label title = Label.New(Kernel.Conf.Name);
                title.AddCssClass("title");
                box.Append(title);

                Label subtitle = Label.New(Kernel.Conf.Subtitle);
                subtitle.AddCssClass("subtitle");
                box.Append(subtitle);

                HeaderBar.TitleWidget = box;
            }

            //Блок кнопок у шапці головного вікна
            {
                //Повідомлення
                {
                    ButtonMessage.Child = Image.NewFromIconName("dialog-information");
                    ButtonMessage.TooltipText = "Повідомлення";
                    ButtonMessage.OnClicked += (sender, args) => ButtonMessageClicked();
                    HeaderBar.PackEnd(ButtonMessage);
                }

                //Повнотекстовий пошук
                {
                    Button button = Button.New();
                    button.Child = Image.NewFromIconName("edit-find");
                    button.TooltipText = "Пошук";
                    button.OnClicked += OnFindClicked;
                    HeaderBar.PackEnd(button);
                }
            }
        }

        Box vBox = Box.New(Orientation.Vertical, 0);
        Box hBox = Box.New(Orientation.Horizontal, 0);
        vBox.Append(hBox);

        CreateLeftMenu(hBox);

        //Створення блокноту
        hBox.Append(NotebookFunc.CreateNotebook(this, true));

        //Приєднання до подій ядра
        NotebookFunc.ConnectingToKernelEvent(Kernel);

        vBox.Append(StatusBar);
        SetChild(vBox);
    }

    public GlobalConfigurationParam? GlobalConfigurationParam { get; set; }
    public ConfigurationParam? OpenConfigurationParam { get; set; } = null;
    public NotebookFunction NotebookFunc { get; } = new();

    /// <summary>
    /// Ініціалізація меню, статус бару
    /// </summary>
    public void SetValue()
    {
        CreateTopMenu();
        SetStatusBar();
    }

    #region FullTextSearch

    void OnFindClicked(Button button, EventArgs args)
    {
        Popover popover = Popover.New();
        popover.Position = PositionType.Bottom;
        popover.SetParent(button);

        SearchEntry entry = SearchEntry.New();
        entry.WidthRequest = 500;

        EventControllerKey contrKey = EventControllerKey.New();
        entry.AddController(contrKey);
        contrKey.OnKeyReleased += (sender, args) =>
        {
            if (args.Keyval == Gdk.Constants.KEY_KP_Enter || args.Keyval == Gdk.Constants.KEY_Return)
                ButtonFindClicked(entry.GetText());
        };

        Box hBox = Box.New(Orientation.Horizontal, 0);
        hBox.Append(entry);

        popover.SetChild(hBox);
        popover.Popup();
    }

    #endregion

    #region Virtual & Abstract Function

    protected abstract Kernel Kernel { get; set; }

    protected virtual void ButtonMessageClicked() { }
    protected virtual void ButtonFindClicked(string text) { }
    protected virtual async Task<bool> OpenDocumentByType(string name) => false;
    protected virtual async Task<bool> OpenDirectoryByType(string name) => false;
    protected virtual async Task<bool> OpenJournalByType(string name) => false;
    protected virtual async Task<bool> OpenRegisterInformationByType(string name) => false;
    protected virtual async Task<bool> OpenRegisterAccumulationByType(string name) => false;
    protected virtual void Settings(LinkButton link) { }
    protected virtual void Service(LinkButton link) { }
    protected virtual void Processing(LinkButton link) { }

    protected virtual void MenuDocuments(Box vBox, Popover? popover = null) { }
    protected virtual void MenuDirectory(Box vBox, Popover? popover = null) { }
    protected virtual void MenuJournals(Box vBox, Popover? popover = null) { }
    protected virtual void MenuReports(Box vBox, Popover? popover = null) { }
    protected virtual void MenuRegisters(Box vBox, Popover? popover = null) { }

    #endregion

    #region TopMenu

    void CreateTopMenu()
    {
        if (Application == null) return;

        //Команда вихід
        {
            SimpleAction action = SimpleAction.New("quit", null);
            action.OnActivate += (_, _) => Application.Quit();
            Application.AddAction(action);
        }

        Menu menu = Menu.New();
        menu.Append("Вихід", "app.quit");

        //Кнопка для меню
        MenuButton button = MenuButton.New();
        button.SetIconName("open-menu-symbolic");
        button.SetMenuModel(menu);

        HeaderBar.PackStart(button);
    }

    #endregion

    #region LeftMenu

    void CreateLeftMenu(Box hbox)
    {
        Box vBox = Box.New(Orientation.Vertical, 0);

        ScrolledWindow scroll = ScrolledWindow.New();
        scroll.SetPolicy(PolicyType.Never, PolicyType.Never);
        scroll.Child = vBox;

        void Add(string name, Action<LinkButton> action, Texture texture)
        {
            Picture picture = Picture.NewForPaintable(texture);
            picture.MarginTop = 5;
            picture.SetSizeRequest(48, 48);

            Box hBoxPic = Box.New(Orientation.Horizontal, 0);
            hBoxPic.Halign = Align.Center;
            hBoxPic.Append(picture);

            Box vBoxItem = Box.New(Orientation.Vertical, 0);
            vBoxItem.Append(hBoxPic);
            vBoxItem.Append(Label.New(name));

            LinkButton link = LinkButton.New("");
            link.Child = vBoxItem;
            link.MarginStart = link.MarginEnd = link.MarginTop = link.MarginBottom = 5;
            link.AddCssClass("left-menu");
            link.TooltipText = name;
            link.OnActivateLink += (_, _) =>
            {
                action.Invoke(link);
                return true;
            };

            vBox.Append(link);
        }

        Add("Документи", Documents, Icon.ForLeftMenu.Documents);
        Add("Журнали", Journals, Icon.ForLeftMenu.Journal);
        Add("Звіти", Reports, Icon.ForLeftMenu.Reports);
        Add("Довідники", Directory, Icon.ForLeftMenu.Directory);
        Add("Регістри", Registers, Icon.ForLeftMenu.Register);
        Add("Сервіс", Service, Icon.ForLeftMenu.Service);
        Add("Обробки", Processing, Icon.ForLeftMenu.Working);
        Add("Налаштування", Settings, Icon.ForLeftMenu.Preferences);

        hbox.Append(scroll);
    }

    void Documents(LinkButton linkButton)
    {
        Popover popover = Popover.New();
        popover.Autohide = true;
        popover.Position = PositionType.Right;
        popover.SetParent(linkButton);

        Box vBox = Box.New(Orientation.Vertical, 0);
        popover.Child = vBox;

        //Всі Документи
        {
            Box hBox = Box.New(Orientation.Horizontal, 0);
            vBox.Append(hBox);

            Expander expander = Expander.New("Всі документи");
            hBox.Append(expander);

            Box vBoxList = Box.New(Orientation.Vertical, 0);
            expander.Child = vBoxList;

            Label labelCaption = Label.New("Документи");
            labelCaption.MarginTop = labelCaption.MarginBottom = 5;
            vBoxList.Append(labelCaption);

            ListBox listBox = ListBox.New();
            listBox.SelectionMode = SelectionMode.Single;

            GestureClick gesture = GestureClick.New();
            listBox.AddController(gesture);
            gesture.OnPressed += async (_, args) =>
            {
                if (args.NPress >= 2)
                {
                    ListBoxRow? selectedRow = listBox.GetSelectedRow();
                    if (selectedRow != null && await OpenDocumentByType(selectedRow.GetName()))
                        popover.Hide();
                }
            };

            ScrolledWindow scroll = ScrolledWindow.New();
            scroll.WidthRequest = 300;
            scroll.HeightRequest = 300;
            scroll.HasFrame = true;
            scroll.SetPolicy(PolicyType.Automatic, PolicyType.Automatic);
            scroll.Child = listBox;

            vBoxList.Append(scroll);

            foreach (KeyValuePair<string, ConfigurationDocuments> documents in Kernel.Conf.Documents.OrderBy(x => x.Value.Name))
            {
                string title = string.IsNullOrEmpty(documents.Value.FullName) ? documents.Value.Name : documents.Value.FullName;

                Label label = Label.New(title);
                label.Halign = Align.Start;

                ListBoxRow row = ListBoxRow.New();
                row.Name = documents.Key;
                row.Child = label;
                listBox.Append(row);
            }
        }

        MenuDocuments(vBox, popover);

        popover.Show();
    }

    void Directory(LinkButton linkButton)
    {
        Popover popover = Popover.New();
        popover.Position = PositionType.Right;
        popover.SetParent(linkButton);

        Box vBox = Box.New(Orientation.Vertical, 0);
        popover.Child = vBox;

        //Всі Довідники
        {
            Box hBox = Box.New(Orientation.Horizontal, 0);
            vBox.Append(hBox);

            Expander expander = Expander.New("Всі довідники");
            hBox.Append(expander);

            Box vBoxList = Box.New(Orientation.Vertical, 0);
            expander.Child = vBoxList;

            Label labelCaption = Label.New("Довідники");
            labelCaption.MarginTop = labelCaption.MarginBottom = 5;
            vBoxList.Append(labelCaption);

            ListBox listBox = ListBox.New();
            listBox.SelectionMode = SelectionMode.Single;

            GestureClick gesture = GestureClick.New();
            listBox.AddController(gesture);
            gesture.OnPressed += async (_, args) =>
            {
                if (args.NPress >= 2)
                {
                    ListBoxRow? selectedRow = listBox.GetSelectedRow();
                    if (selectedRow != null && await OpenDirectoryByType(selectedRow.GetName()))
                        popover.Hide();
                }
            };

            ScrolledWindow scroll = ScrolledWindow.New();
            scroll.WidthRequest = 300;
            scroll.HeightRequest = 300;
            scroll.HasFrame = true;
            scroll.SetPolicy(PolicyType.Automatic, PolicyType.Automatic);
            scroll.Child = listBox;

            vBoxList.Append(scroll);

            foreach (KeyValuePair<string, ConfigurationDirectories> directories in Kernel.Conf.Directories.OrderBy(x => x.Value.Name))
            {
                string title = string.IsNullOrEmpty(directories.Value.FullName) ? directories.Value.Name : directories.Value.FullName;

                Label label = Label.New(title);
                label.Halign = Align.Start;

                ListBoxRow row = ListBoxRow.New();
                row.Name = directories.Key;
                row.Child = label;
                listBox.Append(row);
            }
        }

        MenuDirectory(vBox, popover);

        popover.Show();
    }

    void Journals(LinkButton linkButton)
    {
        Popover popover = Popover.New();
        popover.Position = PositionType.Right;
        popover.SetParent(linkButton);

        Box vBox = Box.New(Orientation.Vertical, 0);
        popover.Child = vBox;

        //Всі Журнали
        {
            Box hBox = Box.New(Orientation.Horizontal, 0);
            vBox.Append(hBox);

            Expander expander = Expander.New("Всі журнали");
            hBox.Append(expander);

            Box vBoxList = Box.New(Orientation.Vertical, 0);
            expander.Child = vBoxList;

            Label labelCaption = Label.New("Журнали");
            labelCaption.MarginTop = labelCaption.MarginBottom = 5;
            vBoxList.Append(labelCaption);

            ListBox listBox = ListBox.New();
            listBox.SelectionMode = SelectionMode.Single;

            GestureClick gesture = GestureClick.New();
            listBox.AddController(gesture);
            gesture.OnPressed += async (_, args) =>
            {
                if (args.NPress >= 2)
                {
                    ListBoxRow? selectedRow = listBox.GetSelectedRow();
                    if (selectedRow != null && await OpenJournalByType(selectedRow.GetName()))
                        popover.Hide();
                }
            };

            ScrolledWindow scroll = ScrolledWindow.New();
            scroll.WidthRequest = 300;
            scroll.HeightRequest = 300;
            scroll.HasFrame = true;
            scroll.SetPolicy(PolicyType.Automatic, PolicyType.Automatic);
            scroll.Child = listBox;

            vBoxList.Append(scroll);

            foreach (KeyValuePair<string, ConfigurationJournals> journal in Kernel.Conf.Journals.OrderBy(x => x.Value.Name))
            {
                string title = journal.Value.Name;

                Label label = Label.New(title);
                label.Halign = Align.Start;

                ListBoxRow row = ListBoxRow.New();
                row.Name = journal.Key;
                row.Child = label;
                listBox.Append(row);
            }
        }

        MenuJournals(vBox, popover);

        popover.Show();
    }

    void Reports(LinkButton linkButton)
    {
        Popover popover = Popover.New();
        popover.Position = PositionType.Right;
        popover.SetParent(linkButton);

        Box vBox = Box.New(Orientation.Vertical, 0);
        popover.Child = vBox;

        MenuReports(vBox, popover);

        popover.Show();
    }

    void Registers(LinkButton linkButton)
    {
        Popover popover = Popover.New();
        popover.Position = PositionType.Right;
        popover.SetParent(linkButton);

        Box vBox = Box.New(Orientation.Vertical, 0);
        popover.Child = vBox;

        //Всі Регістри
        {
            Box hBox = Box.New(Orientation.Horizontal, 0);
            vBox.Append(hBox);

            Expander expanderAll = Expander.New("Всі регістри");
            hBox.Append(expanderAll);

            Box hBoxList = Box.New(Orientation.Horizontal, 0);
            expanderAll.Child = hBoxList;

            //Регістри відомостей
            {
                Box vBoxBlock = Box.New(Orientation.Vertical, 0);
                vBoxBlock.MarginEnd = 5;
                hBoxList.Append(vBoxBlock);

                Label labelCaption = Label.New("Регістри відомостей");
                labelCaption.MarginTop = labelCaption.MarginBottom = 5;
                vBoxBlock.Append(labelCaption);

                ListBox listBox = ListBox.New();
                listBox.SelectionMode = SelectionMode.Single;

                GestureClick gesture = GestureClick.New();
                listBox.AddController(gesture);
                gesture.OnPressed += async (_, args) =>
                {
                    if (args.NPress >= 2)
                    {
                        ListBoxRow? selectedRow = listBox.GetSelectedRow();
                        if (selectedRow != null && await OpenRegisterInformationByType(selectedRow.GetName()))
                            popover.Hide();
                    }
                };

                ScrolledWindow scroll = ScrolledWindow.New();
                scroll.WidthRequest = 300;
                scroll.HeightRequest = 300;
                scroll.HasFrame = true;
                scroll.SetPolicy(PolicyType.Automatic, PolicyType.Automatic);
                scroll.Child = listBox;

                vBoxBlock.Append(scroll);

                foreach (KeyValuePair<string, ConfigurationRegistersInformation> register in Kernel.Conf.RegistersInformation.OrderBy(x => x.Value.Name))
                {
                    string title = string.IsNullOrEmpty(register.Value.FullName) ? register.Value.Name : register.Value.FullName;

                    Label label = Label.New(title);
                    label.Halign = Align.Start;

                    ListBoxRow row = ListBoxRow.New();
                    row.Name = register.Key;
                    row.Child = label;
                    listBox.Append(row);
                }
            }

            //Регістри накопичення
            {
                Box vBoxBlock = Box.New(Orientation.Vertical, 0);
                hBoxList.Append(vBoxBlock);

                Label labelCaption = Label.New("Регістри накопичення");
                labelCaption.MarginTop = labelCaption.MarginBottom = 5;
                vBoxBlock.Append(labelCaption);

                ListBox listBox = ListBox.New();
                listBox.SelectionMode = SelectionMode.Single;

                GestureClick gesture = GestureClick.New();
                listBox.AddController(gesture);
                gesture.OnPressed += async (_, args) =>
                {
                    if (args.NPress >= 2)
                    {
                        ListBoxRow? selectedRow = listBox.GetSelectedRow();
                        if (selectedRow != null && await OpenRegisterAccumulationByType(selectedRow.GetName()))
                            popover.Hide();
                    }
                };

                ScrolledWindow scroll = ScrolledWindow.New();
                scroll.WidthRequest = 300;
                scroll.HeightRequest = 300;
                scroll.HasFrame = true;
                scroll.SetPolicy(PolicyType.Automatic, PolicyType.Automatic);
                scroll.Child = listBox;

                vBoxBlock.Append(scroll);

                foreach (KeyValuePair<string, ConfigurationRegistersAccumulation> register in Kernel.Conf.RegistersAccumulation.OrderBy(x => x.Value.Name))
                {
                    string title = string.IsNullOrEmpty(register.Value.FullName) ? register.Value.Name : register.Value.FullName;

                    Label label = Label.New(title);
                    label.Halign = Align.Start;

                    ListBoxRow row = ListBoxRow.New();
                    row.Name = register.Key;
                    row.Child = label;
                    listBox.Append(row);
                }
            }
        }

        MenuRegisters(vBox, popover);

        popover.Show();
    }

    #endregion

    #region StatusBar

    void SetStatusBar()
    {
        StatusBar.Push(1, $" {Kernel.GetCurrentTypeForm()}, сервер: {OpenConfigurationParam?.DataBaseServer}, база даних: {OpenConfigurationParam?.DataBaseBaseName}");
    }

    #endregion
}