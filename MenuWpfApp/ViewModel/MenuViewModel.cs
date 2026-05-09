using Domain.Commands;
using Domain.Models;
using Domain.Queries;
using MenuWpf.Commands;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace MenuWpf.ViewModel
{
    public class MenuViewModel : BaseViewModel
    {
        private readonly ICreateMenuCommand _createMenuCommand;
        private readonly IUpdateMenuCommand _updateMenuCommand;
        private readonly IDeleteMenuCommand _deleteMenuCommand;
        private readonly IGetAllMenuQuery _getAllMenuQuery;

        private string _inputCode;
        private string _inputName;
        private decimal _inputPrice;
        private string _searchText;
        private MenuModel _selectedMenu;
        private ObservableCollection<MenuModel> _menus;
        private ObservableCollection<MenuModel> _filteredMenus;

        public string InputCode
        {
            get { return _inputCode; }
            set
            {
                if (_inputCode != value)
                {
                    _inputCode = value;
                    OnPropertyChanged(nameof(InputCode));
                }
            }
        }

        public string InputName
        {
            get { return _inputName; }
            set
            {
                if (_inputName != value)
                {
                    _inputName = value;
                    OnPropertyChanged(nameof(InputName));
                }
            }
        }

        public decimal InputPrice
        {
            get { return _inputPrice; }
            set
            {
                if (_inputPrice != value)
                {
                    _inputPrice = value;
                    OnPropertyChanged(nameof(InputPrice));
                }
            }
        }

        public string SearchText
        {
            get { return _searchText; }
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged(nameof(SearchText));
                }
            }
        }

        public MenuModel SelectedMenu
        {
            get { return _selectedMenu; }
            set
            {
                if (_selectedMenu != value)
                {
                    _selectedMenu = value;
                    OnPropertyChanged(nameof(SelectedMenu));

                    // Auto-populate fields when a menu is selected
                    if (_selectedMenu != null)
                    {
                        InputCode = _selectedMenu.Code;
                        InputName = _selectedMenu.Name;
                        InputPrice = _selectedMenu.Price;
                    }
                }
            }
        }

        public ObservableCollection<MenuModel> FilteredMenus
        {
            get { return _filteredMenus; }
            set
            {
                if (_filteredMenus != value)
                {
                    _filteredMenus = value;
                    OnPropertyChanged(nameof(FilteredMenus));
                }
            }
        }
        public string InputPriceDisplay => $"${InputPrice:N2}";

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }

        public MenuViewModel(
            ICreateMenuCommand createMenuCommand,
            IUpdateMenuCommand updateMenuCommand,
            IDeleteMenuCommand deleteMenuCommand,
            IGetAllMenuQuery getAllMenuQuery)
        {
            _createMenuCommand = createMenuCommand;
            _updateMenuCommand = updateMenuCommand;
            _deleteMenuCommand = deleteMenuCommand;
            _getAllMenuQuery = getAllMenuQuery;

            _menus = new ObservableCollection<MenuModel>();
            _filteredMenus = new ObservableCollection<MenuModel>();

            AddCommand = new RelayCommand(Add);
            UpdateCommand = new RelayCommand(Update);
            DeleteCommand = new RelayCommand(Delete);
            SearchCommand = new RelayCommand(Search);
            RefreshCommand = new RelayCommand(Refresh);

            LoadMenus();
        }

        private void LoadMenus()
        {
            var menus = _getAllMenuQuery.Execute();
            _menus.Clear();
            foreach (var menu in menus)
            {
                _menus.Add(menu);
            }
            FilteredMenus = new ObservableCollection<MenuModel>(_menus);
        }

        private void Add(object parameter)
        {
            if (string.IsNullOrWhiteSpace(InputCode) || string.IsNullOrWhiteSpace(InputName) || InputPrice <= 0)
            {
                System.Windows.MessageBox.Show("Please fill all fields correctly");
                return;
            }

            var menu = new MenuModel
            {
                Code = InputCode,
                Name = InputName,
                Price = InputPrice
            };

            _createMenuCommand.Execute(menu);


            ClearFields();
            LoadMenus();
        }

        private void Update(object parameter)
        {
            if (SelectedMenu == null)
            {
                System.Windows.MessageBox.Show("Please select a menu to update.");
                return;
            }

            if (string.IsNullOrWhiteSpace(InputCode) || string.IsNullOrWhiteSpace(InputName) || InputPrice <= 0)
            {
                System.Windows.MessageBox.Show("Please fill all fields correctly.");
                return;
            }

            var menu = new MenuModel
            {
                Id = SelectedMenu.Id,
                Code = InputCode,
                Name = InputName,
                Price = InputPrice
            };

            _updateMenuCommand.Execute(menu);


            ClearFields();
            LoadMenus();
        }

        private void Delete(object parameter)
        {
            if (SelectedMenu == null)
            {
                System.Windows.MessageBox.Show("Please select a menu to delete.");
                return;
            }
            _deleteMenuCommand.Execute(SelectedMenu.Id);

            ClearFields();
            LoadMenus();

        }

        private void Search(object parameter)
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                FilteredMenus = new ObservableCollection<MenuModel>(_menus);
                return;
            }

            var filtered = _menus
                .Where(m => m.Code.Contains(SearchText) || m.Name.Contains(SearchText))
                .ToList();

            FilteredMenus = new ObservableCollection<MenuModel>(filtered);
        }

        private void Refresh(object parameter)
        {
            SearchText = string.Empty;
            ClearFields();
            LoadMenus();
        }

        private void ClearFields()
        {
            InputCode = string.Empty;
            InputName = string.Empty;
            InputPrice = 0;
            SelectedMenu = null;
        }
    }
}