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
public abstract partial class FormConfigurator : Window
{
    protected Statusbar StatusBar = Statusbar.New();
    protected HeaderBar HeaderBar = HeaderBar.New();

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
                Label title = Label.New("КОНФІГУРАТОР");
                title.AddCssClass("title");
                box.Append(title);

                Label subtitle = Label.New(Kernel.Conf.Name + " / " + Kernel.Conf.Subtitle);
                subtitle.AddCssClass("subtitle");
                box.Append(subtitle);

                HeaderBar.TitleWidget = box;
            }
        }

        Box vBox = Box.New(Orientation.Vertical, 0);
        Box hBox = Box.New(Orientation.Horizontal, 0);
        vBox.Append(hBox);

        CreateLeftMenu(hBox);

        //Створення блокноту
        hBox.Append(NotebookFunc.CreateNotebook(this, true));

        vBox.Append(StatusBar);
        SetChild(vBox);
    }

    public GlobalConfigurationParam? GlobalConfigurationParam { get; set; }
    public ConfigurationParam? OpenConfigurationParam { get; set; }
    public NotebookFunction NotebookFunc { get; } = new();

    /// <summary>
    /// Ініціалізація меню, статус бару
    /// </summary>
    public void SetValue()
    {
        CreateTopMenu();
        SetStatusBar();
    }

    #region Virtual & Abstract Function

    protected abstract Kernel Kernel { get; set; }
    public virtual async Task PageConstantBlock(bool isNew, ConfigurationConstantsBlock? block = null) { }
    public virtual async Task PageConstant(bool isNew, ConfigurationConstants? constant = null) { }
    public virtual async Task PageDirectory(bool isNew, ConfigurationDirectories? directory = null) { }
    public virtual async Task PageDocument(bool isNew, ConfigurationDocuments? document = null) { }
    public virtual async Task PageField(bool isNew, Dictionary<string, ConfigurationField> fields, ConfigurationField? field = null, ConfiguratorItemOwner? owner = null) { }
    public virtual async Task PageTablePart(bool isNew, Dictionary<string, ConfigurationTablePart> tabularParts, ConfigurationTablePart? tablePart = null, ConfiguratorItemOwner? owner = null) { }
    public virtual async Task PageJournal(bool isNew = false, ConfigurationJournals? journal = null) { }
    public virtual async Task PageEnum(bool isNew, ConfigurationEnums? enums = null) { }
    public virtual async Task PageEnumField(bool isNew, Dictionary<string, ConfigurationEnumField> fields, ConfigurationEnumField? field = null) { }
    public virtual async Task PageRegisterInformation(bool isNew, ConfigurationRegistersInformation? register = null) { }
    public virtual async Task PageRegisterAccumulation(bool isNew, ConfigurationRegistersAccumulation? register = null) { }
    protected virtual async Task PageSettings() { }
    protected virtual async Task Processing() { }
    protected virtual async Task PageSaveConfiguration() { }
    protected virtual async Task PageConfigurationInfo() { }

    #endregion

    #region TopMenu

    void CreateTopMenu()
    {
        if (Application == null) return;

        {
            Gio.SimpleAction action = Gio.SimpleAction.New("save_configuration", null);
            action.OnActivate += async (_, _) => await PageSaveConfiguration();
            Application.AddAction(action);
        }

        {
            Gio.SimpleAction action = Gio.SimpleAction.New("configuration_info", null);
            action.OnActivate += async (_, _) => await PageConfigurationInfo();
            Application.AddAction(action);
        }

        /*
        {
            SimpleAction action = SimpleAction.New("fulltext_search_configuration", null);
            action.OnActivate += async (_, _) => await PageSaveConfiguration();
            Application.AddAction(action);
        }
        */

        {
            Gio.SimpleAction action = Gio.SimpleAction.New("quit", null);
            action.OnActivate += (_, _) => Application.Quit();
            Application.AddAction(action);
        }

        Gio.Menu menu = Gio.Menu.New();

        //Конфігурація
        {
            Gio.Menu sub = Gio.Menu.New();
            sub.Append("Зберегти конфігурацію", "app.save_configuration");
            sub.Append("Параметри конфігураціЇ", "app.configuration_info");

            /*
            Menu section = Menu.New();
            section.Append("Вигрузити конфігурацію в файл", null);
            section.Append("Загрузити конфігурацію з файлу", null);
            section.Append("Параметри конфігураціЇ", "app.settings_configuration");
            section.Append("Повнотекстовий пошук", "app.fulltext_search_configuration");
            sub.AppendSection(null, section);
            */

            menu.AppendSubmenu("Конфігурація", sub);
        }

        /*
        //Користувачі
        {
            Menu sub = Menu.New();
            sub.Append("Список користувачів", null);
            sub.Append("Додати нового", null);

            menu.AppendSubmenu("Користувачі", sub);
        }
        
        //Вигрузка і загрузка даних
        {
            Menu sub = Menu.New();
            sub.Append("Вигрузити дані", null);
            sub.Append("Загрузити дані", null);

            menu.AppendSubmenu("Вигрузка і загрузка даних", sub);
        }
        */

        menu.Append("Вихід", "app.quit");

        //Основне меню
        {
            MenuButton button = MenuButton.New();
            button.SetIconName("open-menu-symbolic");
            button.SetMenuModel(menu);

            HeaderBar.PackStart(button);
        }

        // Кнопка збереження конфігурації
        {
            Button button = ImageLabelButton.NewWithImageAndText("document-save", "Зберегти");
            button.TooltipText = "Зберегти конфігурацію";
            button.ActionName = "app.save_configuration";

            HeaderBar.PackStart(button);
        }
    }

    #endregion

    #region LeftMenu

    void CreateLeftMenu(Box hbox)
    {
        Box vBox = Box.New(Orientation.Vertical, 0);

        ScrolledWindow scroll = ScrolledWindow.New();
        scroll.SetPolicy(PolicyType.Never, PolicyType.Never);
        scroll.Child = vBox;

        void Add(string name, string? fullname, Action<LinkButton> action, Texture texture)
        {
            Picture picture = Picture.NewForPaintable(texture);
            picture.MarginTop = 5;
            picture.SetSizeRequest(48, 48);

            Box hBoxPic = Box.New(Orientation.Horizontal, 0);
            hBoxPic.Halign = Align.Center;
            hBoxPic.Append(picture);

            Box vBoxItem = Box.New(Orientation.Vertical, 0);
            vBoxItem.Append(hBoxPic);

            Label label = Label.New(name);
            label.Halign = Align.Center;
            label.Justify = Justification.Center;
            label.Wrap = true;
            label.WrapMode = Pango.WrapMode.Word;
            vBoxItem.Append(label);

            LinkButton link = LinkButton.New("");
            link.Child = vBoxItem;
            link.MarginStart = link.MarginEnd = link.MarginTop = link.MarginBottom = 5;
            link.AddCssClass("left-menu");
            link.TooltipText = fullname ?? name;
            link.OnActivateLink += (_, _) =>
            {
                action.Invoke(link);
                return true;
            };

            vBox.Append(link);
        }

        Add("Константи", "Контанти", Constants, Icon.ForLeftMenu.Directory);
        Add("Довідники", "Довідники", Directory, Icon.ForLeftMenu.Directory);
        Add("Документи", "Документи", Documents, Icon.ForLeftMenu.Documents);
        Add("Перелічення", "Перелічення", Enums, Icon.ForLeftMenu.Directory);
        Add("Журнали", "Журнали", Journals, Icon.ForLeftMenu.Journal);
        Add("Регістри інформації", "Регістри інформації", RegistersInformation, Icon.ForLeftMenu.Register);
        Add("Регістри накопичення", "Регістри накопичення", RegistersAccumulation, Icon.ForLeftMenu.Register);
        Add("Налаштування", "Налаштування", async (_) => await PageSettings(), Icon.ForLeftMenu.Preferences);
        Add("Обробки", "Обробки", async (_) => await Processing(), Icon.ForLeftMenu.Working);

        hbox.Append(scroll);
    }

    Popover CreatePopover(LinkButton linkButton)
    {
        Popover popover = Popover.New();
        popover.Position = PositionType.Right;
        popover.SetParent(linkButton);
        popover.WidthRequest = 800;
        popover.HeightRequest = 600;
        return popover;
    }

    void Constants(LinkButton linkButton)
    {
        Popover popover = CreatePopover(linkButton);
        popover.Child = getbox();
        popover.Show();

        async void Activate(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row.Group)
            {
                case "Block" when row.Obj is ConfigurationConstantsBlock block:
                    {
                        await PageConstantBlock(false, block);
                        hide = true;
                        break;
                    }
                case "Const" when row.Obj is ConfigurationConstants constant:
                    {
                        await PageConstant(false, constant);
                        hide = true;
                        break;
                    }
                case "TablePart" when row.ParentObj is ConfigurationConstants constant && row.Obj is ConfigurationTablePart tablePart:
                    {
                        await PageTablePart(false, constant.TabularParts, tablePart, new(ConfiguratorItemOwnerType.Constant, constant));
                        hide = true;
                        break;
                    }
                case "TablePartField" when row.ParentObj is ConfigurationTablePart tablePart && row.Obj is ConfigurationField field:
                    {
                        await PageField(false, tablePart.Fields, field, new(ConfiguratorItemOwnerType.TablePart, tablePart));
                        hide = true;
                        break;
                    }
                default:
                    break;
            }

            if (hide) popover.Hide();
        }

        async void Add()
        {
            await PageConstantBlock(true);
            popover.Hide();
        }

        async Task Copy(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row?.Group)
            {
                case "Block" when row.Obj is ConfigurationConstantsBlock block:
                    {
                        ConfigurationConstantsBlock neBlock = block.Copy();
                        neBlock.Name += Configuration.GetNewRandomName();

                        await PageConstantBlock(true, neBlock);
                        hide = true;
                        break;
                    }
                default:
                    break;
            }

            if (hide) popover.Hide();
        }

        void Delete(ConfiguratorItemRow row)
        {
            switch (row?.Group)
            {
                case "Block" when row.Obj is ConfigurationConstantsBlock block:
                    {
                        Kernel.Conf.ConstantsBlock.Remove(block.Name);
                        break;
                    }
                default:
                    break;
            }
        }

        Box getbox() => new ConfiguratorConstantsTree(Kernel.Conf, Activate, new()
        {
            Add = (_, _) => Add(),
            Edit = (_, rows) =>
            {
                foreach (var row in rows)
                    Activate(row);
            },
            Copy = async (_, rows) =>
            {
                foreach (var row in rows)
                    await Copy(row);
            },
            Delete = async (_, rows) =>
            {
                foreach (var row in rows)
                    Delete(row);
            },
            OpenNewTab = (_) =>
            {
                //Відкрити окремо
                NotebookFunc.CreatePage("Константи", getbox());
                popover.Hide();
            }
        }).Fill();
    }

    void Directory(LinkButton linkButton)
    {
        Popover popover = CreatePopover(linkButton);
        popover.Child = getbox();
        popover.Show();

        async void Activate(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row.Group)
            {
                case "Directories" when row.Obj is ConfigurationDirectories directory:
                    {
                        await PageDirectory(false, directory);
                        hide = true;
                        break;
                    }
                case "Field" when row.ParentObj is ConfigurationDirectories directory && row.Obj is ConfigurationField field:
                    {
                        await PageField(false, directory.Fields, field, new(ConfiguratorItemOwnerType.Directory, directory));
                        hide = true;
                        break;
                    }
                case "TablePart" when row.ParentObj is ConfigurationDirectories directory && row.Obj is ConfigurationTablePart tablePart:
                    {
                        await PageTablePart(false, directory.TabularParts, tablePart, new(ConfiguratorItemOwnerType.Directory, directory));
                        hide = true;
                        break;
                    }
                case "TablePartField" when row.ParentObj is ConfigurationTablePart tablePart && row.Obj is ConfigurationField field:
                    {
                        await PageField(false, tablePart.Fields, field, new(ConfiguratorItemOwnerType.TablePart, tablePart));
                        hide = true;
                        break;
                    }
                default:
                    break;
            }

            if (hide) popover.Hide();
        }

        async void Add()
        {
            await PageDirectory(true);
            popover.Hide();
        }

        async Task Copy(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row?.Group)
            {
                case "Directories" when row.Obj is ConfigurationDirectories directory:
                    {
                        ConfigurationDirectories newDirectory = directory.Copy();
                        newDirectory.Name += Configuration.GetNewRandomName();

                        //Нові назви таблиць для таб частин
                        foreach (var tablePart in newDirectory.TabularParts.Values)
                            tablePart.Table = await Configuration.GetNewUnigueTableName(Kernel);

                        await PageDirectory(true, newDirectory);
                        hide = true;
                        break;
                    }
                default:
                    break;
            }

            if (hide) popover.Hide();
        }

        void Delete(ConfiguratorItemRow row)
        {
            switch (row?.Group)
            {
                case "Directories" when row.Obj is ConfigurationDirectories directory:
                    {
                        Kernel.Conf.Directories.Remove(directory.Name);
                        break;
                    }
                /*
                case "Field" when row.Obj is ConfigurationField field && row.ParentObj is ConfigurationDirectories directory:
                    {
                        directory.Fields.Remove(field.Name);
                        break;
                    }
                case "TablePart" when row.Obj is ConfigurationTablePart tablePart && row.ParentObj is ConfigurationDirectories directory:
                    {
                        directory.TabularParts.Remove(tablePart.Name);
                        break;
                    }
                */
                default:
                    break;
            }
        }

        Box getbox() => new ConfiguratorDirectoriesTree(Kernel.Conf, Activate, new()
        {
            Add = (_, _) => Add(),
            Edit = (_, rows) =>
            {
                foreach (var row in rows)
                    Activate(row);
            },
            Copy = async (_, rows) =>
            {
                foreach (var row in rows)
                    await Copy(row);
            },
            Delete = async (_, rows) =>
            {
                if (await Message.Request(NotebookFunc.BasicForm, "Питання", $"Видалити?") == Message.YesNo.Yes)
                {
                    foreach (var row in rows)
                        Delete(row);
                }
            },
            OpenNewTab = (_) =>
            {
                //Відкрити окремо
                NotebookFunc.CreatePage("Довідники", getbox());
                popover.Hide();
            }
        }).Fill();
    }

    void Documents(LinkButton linkButton)
    {
        Popover popover = CreatePopover(linkButton);
        popover.Child = getbox();
        popover.Show();

        async void Activate(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row.Group)
            {
                case "Documents" when row.Obj is ConfigurationDocuments document:
                    {
                        await PageDocument(false, document);
                        hide = true;
                        break;
                    }
                case "Field" when row.ParentObj is ConfigurationDocuments document && row.Obj is ConfigurationField field:
                    {
                        await PageField(false, document.Fields, field, new(ConfiguratorItemOwnerType.Document, document));
                        hide = true;
                        break;
                    }
                case "TablePart" when row.ParentObj is ConfigurationDocuments document && row.Obj is ConfigurationTablePart tablePart:
                    {
                        await PageTablePart(false, document.TabularParts, tablePart, new(ConfiguratorItemOwnerType.Document, document));
                        hide = true;
                        break;
                    }
                case "TablePartField" when row.ParentObj is ConfigurationTablePart tablePart && row.Obj is ConfigurationField field:
                    {
                        await PageField(false, tablePart.Fields, field, new(ConfiguratorItemOwnerType.TablePart, tablePart));
                        hide = true;
                        break;
                    }
                default:
                    break;
            }

            if (hide) popover.Hide();
        }

        async void Add()
        {
            await PageDocument(true);
            popover.Hide();
        }

        async Task Copy(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row?.Group)
            {
                case "Documents" when row.Obj is ConfigurationDocuments document:
                    {
                        ConfigurationDocuments newDocument = document.Copy();
                        newDocument.Name += Configuration.GetNewRandomName();

                        //Нові назви таблиць для таб частин
                        foreach (var tablePart in newDocument.TabularParts.Values)
                            tablePart.Table = await Configuration.GetNewUnigueTableName(Kernel);

                        await PageDocument(true, newDocument);
                        hide = true;
                        break;
                    }
                default:
                    break;
            }

            if (hide) popover.Hide();
        }

        void Delete(ConfiguratorItemRow row)
        {
            switch (row?.Group)
            {
                case "Documents" when row.Obj is ConfigurationDocuments document:
                    {
                        Kernel.Conf.Documents.Remove(document.Name);
                        break;
                    }
                default:
                    break;
            }
        }

        Box getbox() => new ConfiguratorDocumentsTree(Kernel.Conf, Activate, new()
        {
            Add = async (_, _) => Add(),
            Edit = (_, rows) =>
            {
                foreach (var row in rows)
                    Activate(row);
            },
            Copy = async (_, rows) =>
            {
                foreach (var row in rows)
                    await Copy(row);
            },
            Delete = async (_, rows) =>
            {
                if (await Message.Request(NotebookFunc.BasicForm, "Питання", $"Видалити?") == Message.YesNo.Yes)
                {
                    foreach (var row in rows)
                        Delete(row);
                }
            },
            OpenNewTab = (_) =>
            {
                //Відкрити окремо
                NotebookFunc.CreatePage("Документи", getbox());
                popover.Hide();
            }
        }).Fill();
    }

    void Journals(LinkButton linkButton)
    {
        Popover popover = CreatePopover(linkButton);
        popover.Child = getbox();
        popover.Show();

        async void Activate(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row.Group)
            {
                case "Journals" when row.Obj is ConfigurationJournals journal:
                    {
                        await PageJournal(false, journal);
                        hide = true;
                        break;
                    }
                case "Field":
                    {

                        break;
                    }
                default:
                    break;
            }

            if (hide) popover.Hide();
        }

        async void Add()
        {
            await PageJournal(true);
            popover.Hide();
        }

        async Task Copy(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row?.Group)
            {
                case "Journals" when row.Obj is ConfigurationJournals journal:
                    {
                        ConfigurationJournals newJournal = journal.Copy();
                        newJournal.Name += Configuration.GetNewRandomName();

                        await PageJournal(true, newJournal);
                        hide = true;
                        break;
                    }
                default:
                    break;
            }

            if (hide) popover.Hide();
        }

        void Delete(ConfiguratorItemRow row)
        {
            switch (row?.Group)
            {
                case "Journals" when row.Obj is ConfigurationJournals journal:
                    {
                        Kernel.Conf.Journals.Remove(journal.Name);
                        break;
                    }
                default:
                    break;
            }
        }

        Box getbox() => new ConfiguratorJournalsTree(Kernel.Conf, Activate, new ConfiguratorTree.ToolbarAction()
        {
            Add = async (_, _) => Add(),
            Edit = (_, rows) =>
            {
                foreach (var row in rows)
                    Activate(row);
            },
            Copy = async (_, rows) =>
            {
                foreach (var row in rows)
                    await Copy(row);
            },
            Delete = async (_, rows) =>
            {
                if (await Message.Request(NotebookFunc.BasicForm, "Питання", $"Видалити?") == Message.YesNo.Yes)
                {
                    foreach (var row in rows)
                        Delete(row);
                }
            },
            OpenNewTab = (_) =>
            {
                //Відкрити окремо
                NotebookFunc.CreatePage("Журнали", getbox());
                popover.Hide();
            }
        }).Fill();
    }

    void Enums(LinkButton linkButton)
    {
        Popover popover = CreatePopover(linkButton);
        popover.Child = getbox();
        popover.Show();

        async void Activate(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row.Group)
            {
                case "Enums" when row.Obj is ConfigurationEnums enums:
                    {
                        await PageEnum(false, enums);
                        hide = true;
                        break;
                    }
                case "Field" when row.ParentObj is ConfigurationEnums enums && row.Obj is ConfigurationEnumField field:
                    {
                        await PageEnumField(false, enums.Fields, field);
                        hide = true;
                        break;
                    }
                default:
                    break;
            }

            if (hide) popover.Hide();
        }

        async void Add()
        {
            await PageEnum(true);
            popover.Hide();
        }

        async Task Copy(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row?.Group)
            {
                case "Enums" when row.Obj is ConfigurationEnums enums:
                    {
                        ConfigurationEnums newEnums = enums.Copy();
                        newEnums.Name += Configuration.GetNewRandomName();

                        await PageEnum(true, newEnums);
                        hide = true;
                        break;
                    }
                default:
                    break;
            }

            if (hide) popover.Hide();
        }

        void Delete(ConfiguratorItemRow row)
        {
            switch (row?.Group)
            {
                case "Enums" when row.Obj is ConfigurationEnums enums:
                    {
                        Kernel.Conf.Enums.Remove(enums.Name);
                        break;
                    }
                default:
                    break;
            }
        }

        Box getbox() => new ConfiguratorEnumsTree(Kernel.Conf, Activate, new ConfiguratorTree.ToolbarAction()
        {
            Add = async (_, _) => Add(),
            Edit = (_, rows) =>
            {
                foreach (var row in rows)
                    Activate(row);
            },
            Copy = async (_, rows) =>
            {
                foreach (var row in rows)
                    await Copy(row);
            },
            Delete = async (_, rows) =>
            {
                if (await Message.Request(NotebookFunc.BasicForm, "Питання", $"Видалити?") == Message.YesNo.Yes)
                {
                    foreach (var row in rows)
                        Delete(row);
                }
            },
            OpenNewTab = (_) =>
            {
                //Відкрити окремо
                NotebookFunc.CreatePage("Перелічення", getbox());
                popover.Hide();
            }
        }).Fill();
    }

    void RegistersInformation(LinkButton linkButton)
    {
        Popover popover = CreatePopover(linkButton);
        popover.Child = getbox();
        popover.Show();

        async void Activate(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row.Group)
            {
                case "RegistersInformation" when row.Obj is ConfigurationRegistersInformation register:
                    {
                        await PageRegisterInformation(false, register);
                        hide = true;
                        break;
                    }
                case "DimensionField" when row.ParentObj is ConfigurationRegistersInformation register && row.Obj is ConfigurationField field:
                    {
                        await PageField(false, register.DimensionFields, field, new(ConfiguratorItemOwnerType.RegisterInformation, register));
                        hide = true;
                        break;
                    }
                case "ResourcesField" when row.ParentObj is ConfigurationRegistersInformation register && row.Obj is ConfigurationField field:
                    {
                        await PageField(false, register.DimensionFields, field, new(ConfiguratorItemOwnerType.RegisterInformation, register));
                        hide = true;
                        break;
                    }
                case "PropertyField" when row.ParentObj is ConfigurationRegistersInformation register && row.Obj is ConfigurationField field:
                    {
                        await PageField(false, register.DimensionFields, field, new(ConfiguratorItemOwnerType.RegisterInformation, register));
                        hide = true;
                        break;
                    }
                default:
                    return;
            }

            if (hide) popover.Hide();
        }

        async void Add()
        {
            await PageRegisterInformation(true);
            popover.Hide();
        }

        async Task Copy(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row?.Group)
            {
                case "RegistersInformation" when row.Obj is ConfigurationRegistersInformation register:
                    {
                        ConfigurationRegistersInformation newRegister = register.Copy();
                        newRegister.Name += Configuration.GetNewRandomName();

                        await PageRegisterInformation(true, newRegister);
                        hide = true;
                        break;
                    }
                default:
                    break;
            }

            if (hide) popover.Hide();
        }

        void Delete(ConfiguratorItemRow row)
        {
            switch (row?.Group)
            {
                case "RegistersInformation" when row.Obj is ConfigurationRegistersInformation register:
                    {
                        Kernel.Conf.RegistersInformation.Remove(register.Name);
                        break;
                    }
                default:
                    break;
            }
        }

        Box getbox() => new ConfiguratorRegistersInformationTree(Kernel.Conf, Activate, new ConfiguratorTree.ToolbarAction()
        {
            Add = (_, _) => Add(),
            Edit = (_, rows) =>
            {
                foreach (var row in rows)
                    Activate(row);
            },
            Copy = async (_, rows) =>
            {
                foreach (var row in rows)
                    await Copy(row);
            },
            Delete = async (_, rows) =>
            {
                if (await Message.Request(NotebookFunc.BasicForm, "Питання", $"Видалити?") == Message.YesNo.Yes)
                {
                    foreach (var row in rows)
                        Delete(row);
                }
            },
            OpenNewTab = (_) =>
            {
                //Відкрити в новій вкладці
                NotebookFunc.CreatePage("Регістри інформації", getbox());
                popover.Hide();
            }
        }).Fill();
    }

    void RegistersAccumulation(LinkButton linkButton)
    {
        Popover popover = CreatePopover(linkButton);
        popover.Child = getbox();
        popover.Show();

        async void Activate(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row.Group)
            {
                case "RegistersAccumulation" when row.Obj is ConfigurationRegistersAccumulation register:
                    {
                        await PageRegisterAccumulation(false, register);
                        hide = true;
                        break;
                    }
                case "DimensionField" when row.ParentObj is ConfigurationRegistersAccumulation register && row.Obj is ConfigurationField field:
                    {
                        await PageField(false, register.DimensionFields, field, new(ConfiguratorItemOwnerType.RegisterAccumulation, register));
                        hide = true;
                        break;
                    }
                case "ResourcesField" when row.ParentObj is ConfigurationRegistersAccumulation register && row.Obj is ConfigurationField field:
                    {
                        await PageField(false, register.DimensionFields, field, new(ConfiguratorItemOwnerType.RegisterAccumulation, register));
                        hide = true;
                        break;
                    }
                case "PropertyField" when row.ParentObj is ConfigurationRegistersAccumulation register && row.Obj is ConfigurationField field:
                    {
                        await PageField(false, register.DimensionFields, field, new(ConfiguratorItemOwnerType.RegisterAccumulation, register));
                        hide = true;
                        break;
                    }
                case "TablePart" when row.ParentObj is ConfigurationRegistersAccumulation register && row.Obj is ConfigurationTablePart tablePart:
                    {
                        await PageTablePart(false, register.TabularParts, tablePart, new(ConfiguratorItemOwnerType.RegisterAccumulation, register));
                        hide = true;
                        break;
                    }
                case "TablePartField" when row.ParentObj is ConfigurationTablePart tablePart && row.Obj is ConfigurationField field:
                    {
                        await PageField(false, tablePart.Fields, field, new(ConfiguratorItemOwnerType.TablePart, tablePart));
                        hide = true;
                        break;
                    }
                default:
                    return;
            }

            if (hide) popover.Hide();
        }

        async void Add()
        {
            await PageRegisterAccumulation(true);
            popover.Hide();
        }

        async Task Copy(ConfiguratorItemRow row)
        {
            bool hide = false;
            switch (row?.Group)
            {
                case "RegistersAccumulation" when row.Obj is ConfigurationRegistersAccumulation register:
                    {
                        ConfigurationRegistersAccumulation newRegister = register.Copy();
                        newRegister.Name += Configuration.GetNewRandomName();

                        //Нові назви таблиць для таб частин
                        foreach (var tablePart in newRegister.TabularParts.Values)
                            tablePart.Table = await Configuration.GetNewUnigueTableName(Kernel);

                        await PageRegisterAccumulation(true, newRegister);
                        hide = true;
                        break;
                    }
                default:
                    break;
            }

            if (hide) popover.Hide();
        }

        void Delete(ConfiguratorItemRow row)
        {
            switch (row?.Group)
            {
                case "RegistersAccumulation" when row.Obj is ConfigurationRegistersAccumulation register:
                    {
                        Kernel.Conf.RegistersAccumulation.Remove(register.Name);
                        break;
                    }
                default:
                    break;
            }
        }

        Box getbox() => new ConfiguratorRegistersAccumulationTree(Kernel.Conf, Activate, new()
        {
            Add = (_, _) => Add(),
            Edit = (_, rows) =>
            {
                foreach (var row in rows)
                    Activate(row);
            },
            Copy = async (_, rows) =>
            {
                foreach (var row in rows)
                    await Copy(row);
            },
            Delete = async (_, rows) =>
            {
                if (await Message.Request(NotebookFunc.BasicForm, "Питання", $"Видалити?") == Message.YesNo.Yes)
                {
                    foreach (var row in rows)
                        Delete(row);
                }
            },
            OpenNewTab = _ =>
            {
                //Відкрити окремо
                NotebookFunc.CreatePage("Регістри накопичення", getbox());
                popover.Hide();
            }
        }).Fill();
    }

    #endregion

    #region StatusBar

    void SetStatusBar()
    {
        StatusBar.Push(1, $" {Kernel.GetCurrentTypeForm()}, сервер: {OpenConfigurationParam?.DataBaseServer}, база даних: {OpenConfigurationParam?.DataBaseBaseName}");
    }

    #endregion
}