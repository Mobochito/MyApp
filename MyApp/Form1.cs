using ApplicationLayer.UseCases;
using Domain;

namespace MyApp
{
    public partial class Form1 : Form
    {
        private readonly AddPeopleUseCase _addPeopleUseCase;
        private readonly UpdatePeopleUseCase _updatePeopleUseCase;
        private readonly DeletePeopleUseCase _deletePeopleUseCase;
        private readonly GetPeopleUseCase _getPeopleUseCase;
        private readonly DataGridView _peopleGrid = new();
        private readonly TextBox _nameTextBox = new();
        private readonly DateTimePicker _birthdatePicker = new();
        private readonly Button _addButton = new();
        private readonly Button _updateButton = new();
        private readonly Button _deleteButton = new();
        private readonly Button _refreshButton = new();
        private PeopleEntity? _selectedPerson;
        private static readonly Color Ink = Color.FromArgb(27, 43, 65);
        private static readonly Color Canvas = Color.FromArgb(241, 245, 249);
        private static readonly Color Accent = Color.FromArgb(242, 193, 78);
        private static readonly Color MutedText = Color.FromArgb(103, 117, 136);

        public Form1(
            AddPeopleUseCase addPeopleUseCase,
            UpdatePeopleUseCase updatePeopleUseCase,
            DeletePeopleUseCase deletePeopleUseCase,
            GetPeopleUseCase getPeopleUseCase)
        {
            _addPeopleUseCase = addPeopleUseCase;
            _updatePeopleUseCase = updatePeopleUseCase;
            _deletePeopleUseCase = deletePeopleUseCase;
            _getPeopleUseCase = getPeopleUseCase;

            InitializeComponent();
            InitializeCrudForm();
        }

        private void InitializeCrudForm()
        {
            Text = "Personas";
            ClientSize = new Size(1040, 700);
            MinimumSize = new Size(780, 580);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Canvas;
            Font = new Font("Segoe UI", 10F);

            _nameTextBox.Dock = DockStyle.Fill;
            _nameTextBox.BorderStyle = BorderStyle.FixedSingle;
            _birthdatePicker.Dock = DockStyle.Fill;
            _birthdatePicker.Format = DateTimePickerFormat.Short;
            _birthdatePicker.MaxDate = DateTime.Today;

            ConfigureButton(_addButton, "Agregar persona", Accent, Ink);
            ConfigureButton(_updateButton, "Guardar cambios", Ink, Color.White);
            ConfigureButton(_deleteButton, "Eliminar", Color.White, Color.FromArgb(177, 67, 67));
            ConfigureButton(_refreshButton, "Actualizar lista", Color.FromArgb(52, 72, 99), Color.White);
            _updateButton.Enabled = false;
            _deleteButton.Enabled = false;

            _peopleGrid.Dock = DockStyle.Fill;
            _peopleGrid.ReadOnly = true;
            _peopleGrid.AllowUserToAddRows = false;
            _peopleGrid.AllowUserToDeleteRows = false;
            _peopleGrid.AutoGenerateColumns = false;
            _peopleGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _peopleGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _peopleGrid.MultiSelect = false;
            _peopleGrid.RowHeadersVisible = false;
            _peopleGrid.BorderStyle = BorderStyle.None;
            _peopleGrid.BackgroundColor = Color.White;
            _peopleGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _peopleGrid.GridColor = Color.FromArgb(230, 235, 241);
            _peopleGrid.EnableHeadersVisualStyles = false;
            _peopleGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            _peopleGrid.ColumnHeadersHeight = 44;
            _peopleGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 252);
            _peopleGrid.ColumnHeadersDefaultCellStyle.ForeColor = MutedText;
            _peopleGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
            _peopleGrid.DefaultCellStyle.BackColor = Color.White;
            _peopleGrid.DefaultCellStyle.ForeColor = Ink;
            _peopleGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 232, 245);
            _peopleGrid.DefaultCellStyle.SelectionForeColor = Ink;
            _peopleGrid.DefaultCellStyle.Padding = new Padding(10, 4, 10, 4);
            _peopleGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);
            _peopleGrid.RowTemplate.Height = 42;
            _peopleGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(PeopleEntity.Name),
                HeaderText = "Nombre",
                FillWeight = 60
            });
            _peopleGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(PeopleEntity.Birthdate),
                HeaderText = "Fecha de nacimiento",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "d" },
                FillWeight = 40
            });
            _peopleGrid.SelectionChanged += PeopleGridSelectionChanged;

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 116,
                BackColor = Ink,
                Padding = new Padding(30, 20, 28, 18)
            };
            header.Controls.Add(new Label
            {
                Text = "Personas",
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 22F),
                Location = new Point(30, 17)
            });
            header.Controls.Add(new Label
            {
                Text = "Administra nombres y fechas de nacimiento",
                AutoSize = true,
                ForeColor = Color.FromArgb(195, 207, 222),
                Font = new Font("Segoe UI", 10F),
                Location = new Point(33, 62)
            });
            _refreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _refreshButton.Location = new Point(Width - _refreshButton.Width - 54, 39);
            header.Controls.Add(_refreshButton);
            header.Resize += (_, _) =>
                _refreshButton.Location = new Point(header.ClientSize.Width - _refreshButton.Width - 28, 39);

            var editor = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 194,
                BackColor = Color.White,
                Padding = new Padding(28, 18, 28, 20),
                ColumnCount = 2,
                RowCount = 4
            };
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            editor.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var sectionTitle = new Label
            {
                Text = "Datos de la persona",
                AutoSize = true,
                ForeColor = Ink,
                Font = new Font("Segoe UI Semibold", 13F),
                Anchor = AnchorStyles.Left
            };
            editor.Controls.Add(sectionTitle, 0, 0);
            editor.SetColumnSpan(sectionTitle, 2);
            editor.Controls.Add(CreateFieldLabel("Nombre"), 0, 1);
            editor.Controls.Add(CreateFieldLabel("Fecha de nacimiento"), 1, 1);
            editor.Controls.Add(_nameTextBox, 0, 2);
            editor.Controls.Add(_birthdatePicker, 1, 2);

            var buttons = new FlowLayoutPanel
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 8, 0, 0)
            };
            buttons.Controls.AddRange([_addButton, _updateButton, _deleteButton]);
            editor.Controls.Add(buttons, 0, 3);
            editor.SetColumnSpan(buttons, 2);

            _addButton.Click += AddPersonClicked;
            _updateButton.Click += UpdatePersonClicked;
            _deleteButton.Click += DeletePersonClicked;
            _refreshButton.Click += RefreshPeopleClicked;

            Controls.Add(_peopleGrid);
            Controls.Add(editor);
            Controls.Add(header);
        }

        private static Label CreateFieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                ForeColor = MutedText,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                Margin = new Padding(0, 0, 0, 4)
            };
        }

        private static void ConfigureButton(Button button, string text, Color backColor, Color foreColor)
        {
            button.Text = text;
            button.AutoSize = true;
            button.MinimumSize = new Size(116, 38);
            button.Padding = new Padding(12, 0, 12, 0);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.Font = new Font("Segoe UI Semibold", 9F);
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadPeopleAsync();
        }

        private async void AddPersonClicked(object? sender, EventArgs e)
        {
            try
            {
                var person = new PeopleEntity(_nameTextBox.Text, _birthdatePicker.Value.Date);
                await _addPeopleUseCase.Add(person);
                await LoadPeopleAsync();
                ClearForm();
            }
            catch (Exception exception)
            {
                ShowError(exception);
            }
        }

        private async void UpdatePersonClicked(object? sender, EventArgs e)
        {
            if (_selectedPerson is null)
            {
                return;
            }

            try
            {
                var updatedPerson = PeopleEntity.Rehydrate(
                    _selectedPerson.Id,
                    _nameTextBox.Text,
                    _birthdatePicker.Value.Date);
                await _updatePeopleUseCase.Update(updatedPerson);
                await LoadPeopleAsync();
                ClearForm();
            }
            catch (Exception exception)
            {
                ShowError(exception);
            }
        }

        private async void DeletePersonClicked(object? sender, EventArgs e)
        {
            if (_selectedPerson is null)
            {
                return;
            }

            var result = MessageBox.Show(
                $"¿Deseas eliminar a {_selectedPerson.Name}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await _deletePeopleUseCase.Delete(_selectedPerson.Id);
                await LoadPeopleAsync();
                ClearForm();
            }
            catch (Exception exception)
            {
                ShowError(exception);
            }
        }

        private async void RefreshPeopleClicked(object? sender, EventArgs e)
        {
            await LoadPeopleAsync();
        }

        private async Task LoadPeopleAsync()
        {
            try
            {
                var people = await _getPeopleUseCase.Get();
                _peopleGrid.DataSource = people.ToList();
                ClearForm();
            }
            catch (Exception exception)
            {
                ShowError(exception);
            }
        }

        private void PeopleGridSelectionChanged(object? sender, EventArgs e)
        {
            _selectedPerson = _peopleGrid.SelectedRows.Count > 0
                ? _peopleGrid.SelectedRows[0].DataBoundItem as PeopleEntity
                : null;

            _updateButton.Enabled = _selectedPerson is not null;
            _deleteButton.Enabled = _selectedPerson is not null;

            if (_selectedPerson is not null)
            {
                _nameTextBox.Text = _selectedPerson.Name;
                _birthdatePicker.Value = _selectedPerson.Birthdate.Date;
            }
        }

        private void ClearForm()
        {
            _peopleGrid.ClearSelection();
            _selectedPerson = null;
            _nameTextBox.Clear();
            _birthdatePicker.Value = DateTime.Today;
            _updateButton.Enabled = false;
            _deleteButton.Enabled = false;
        }

        private void ShowError(Exception exception)
        {
            MessageBox.Show(
                exception.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
