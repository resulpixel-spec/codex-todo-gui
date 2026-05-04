namespace TodoApp;

public class MainForm : Form
{
    private readonly ITaskService _service;
    private bool _suppressCheckEvent;
    private int _editingIndex = -1;

    private readonly TextBox _inputBox = new();
    private readonly Button _addButton = new();
    private readonly CheckedListBox _taskList = new();
    private readonly Button _doneButton = new();
    private readonly Button _editButton = new();
    private readonly Button _deleteButton = new();

    public MainForm(ITaskService service)
    {
        _service = service;
        Text = "Todo App";
        Size = new Size(520, 540);
        MinimumSize = new Size(400, 380);
        StartPosition = FormStartPosition.CenterScreen;
        BuildLayout();
        WireEvents();
        RefreshList();
    }

    private void BuildLayout()
    {
        var outer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            Padding = new Padding(12),
            GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
        };
        outer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        outer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        outer.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // --- Input row ---
        var inputRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
            Margin = new Padding(0, 0, 0, 8),
            Padding = new Padding(0),
            GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
            Height = 34,
        };
        inputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inputRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _inputBox.Dock = DockStyle.Fill;
        _inputBox.Font = new Font("Segoe UI", 11);
        _inputBox.Margin = new Padding(0, 0, 6, 0);
        _inputBox.PlaceholderText = "Skriv en ny opgave...";

        _addButton.Text = "Add";
        _addButton.Dock = DockStyle.Fill;
        _addButton.Font = new Font("Segoe UI", 11);
        _addButton.MinimumSize = new Size(75, 0);

        inputRow.Controls.Add(_inputBox, 0, 0);
        inputRow.Controls.Add(_addButton, 1, 0);

        // --- Task list ---
        _taskList.Dock = DockStyle.Fill;
        _taskList.Font = new Font("Segoe UI", 11);
        _taskList.CheckOnClick = true;
        _taskList.Margin = new Padding(0, 0, 0, 8);
        _taskList.BorderStyle = BorderStyle.Fixed3D;
        _taskList.DrawMode = DrawMode.OwnerDrawFixed;
        _taskList.ItemHeight = 26;
        _taskList.DrawItem += OnDrawTaskItem;

        // --- Button row ---
        var buttonRow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0),
            AutoSize = true,
        };

        _doneButton.Text = "Mark as Done";
        _doneButton.AutoSize = true;
        _doneButton.Font = new Font("Segoe UI", 11);
        _doneButton.Padding = new Padding(6, 2, 6, 2);
        _doneButton.Margin = new Padding(0, 0, 8, 0);

        _editButton.Text = "Edit";
        _editButton.AutoSize = true;
        _editButton.Font = new Font("Segoe UI", 11);
        _editButton.Padding = new Padding(6, 2, 6, 2);
        _editButton.Margin = new Padding(0, 0, 8, 0);

        _deleteButton.Text = "Delete";
        _deleteButton.AutoSize = true;
        _deleteButton.Font = new Font("Segoe UI", 11);
        _deleteButton.Padding = new Padding(6, 2, 6, 2);
        _deleteButton.ForeColor = Color.Firebrick;

        buttonRow.Controls.Add(_doneButton);
        buttonRow.Controls.Add(_editButton);
        buttonRow.Controls.Add(_deleteButton);

        outer.Controls.Add(inputRow, 0, 0);
        outer.Controls.Add(_taskList, 0, 1);
        outer.Controls.Add(buttonRow, 0, 2);

        Controls.Add(outer);
    }

    private void OnDrawTaskItem(object? sender, DrawItemEventArgs e)
    {
        var tasks = _service.GetAll();
        if (e.Index < 0 || e.Index >= tasks.Count) return;

        var task = tasks[e.Index];
        e.DrawBackground();

        var checkBounds = new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 4, 16, 16);
        ControlPaint.DrawCheckBox(
            e.Graphics,
            checkBounds,
            task.IsDone
                ? ButtonState.Checked | ButtonState.Flat
                : ButtonState.Normal | ButtonState.Flat);

        var textColor = task.IsDone ? Color.Gray : e.ForeColor;
        var font = task.IsDone
            ? new Font(e.Font!, e.Font!.Style | FontStyle.Strikeout)
            : e.Font!;

        var textRect = new Rectangle(
            checkBounds.Right + 6,
            e.Bounds.Y,
            e.Bounds.Width - checkBounds.Right - 8,
            e.Bounds.Height);

        TextRenderer.DrawText(
            e.Graphics,
            task.Text,
            font,
            textRect,
            textColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

        if (task.IsDone) font.Dispose();

        e.DrawFocusRectangle();
    }

    private void WireEvents()
    {
        _addButton.Click += (_, _) => AddOrSave();
        _inputBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                AddOrSave();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape && _editingIndex >= 0)
            {
                CancelEdit();
                e.SuppressKeyPress = true;
            }
        };
        _taskList.ItemCheck += OnItemCheck;
        _taskList.DoubleClick += (_, _) => BeginEdit();
        _doneButton.Click += (_, _) => MarkAsDone();
        _editButton.Click += (_, _) => BeginEdit();
        _deleteButton.Click += (_, _) => DeleteSelected();
    }

    private void RefreshList()
    {
        _suppressCheckEvent = true;
        var prevIndex = _taskList.SelectedIndex;
        _taskList.Items.Clear();
        foreach (var task in _service.GetAll())
            _taskList.Items.Add(task.Text, task.IsDone);
        if (prevIndex >= 0 && prevIndex < _taskList.Items.Count)
            _taskList.SelectedIndex = prevIndex;
        _suppressCheckEvent = false;
    }

    private void AddOrSave()
    {
        if (_editingIndex >= 0)
            SaveEdit();
        else
            AddTask();
    }

    private void AddTask()
    {
        var text = _inputBox.Text.Trim();
        if (string.IsNullOrEmpty(text)) return;

        _service.Add(text);
        _inputBox.Clear();
        _inputBox.Focus();
        RefreshList();
        _taskList.SelectedIndex = _taskList.Items.Count - 1;
    }

    private void BeginEdit()
    {
        var index = _taskList.SelectedIndex;
        if (index < 0) return;
        _editingIndex = index;
        _inputBox.Text = _service.GetAll()[index].Text;
        _inputBox.SelectAll();
        _inputBox.Focus();
        _addButton.Text = "Save";
        _inputBox.PlaceholderText = "Rediger opgave...";
    }

    private void SaveEdit()
    {
        var text = _inputBox.Text.Trim();
        if (string.IsNullOrEmpty(text)) return;
        var task = _service.GetAll()[_editingIndex];
        _service.Edit(task.Id, text);
        var savedIndex = _editingIndex;
        CancelEdit();
        RefreshList();
        _taskList.SelectedIndex = savedIndex;
    }

    private void CancelEdit()
    {
        _editingIndex = -1;
        _inputBox.Clear();
        _inputBox.Focus();
        _addButton.Text = "Add";
        _inputBox.PlaceholderText = "Skriv en ny opgave...";
    }

    private void OnItemCheck(object? sender, ItemCheckEventArgs e)
    {
        if (_suppressCheckEvent) return;
        var task = _service.GetAll()[e.Index];
        var isDone = e.NewValue == CheckState.Checked;
        BeginInvoke(() =>
        {
            _service.SetDone(task.Id, isDone);
            _taskList.Invalidate();
        });
    }

    private void MarkAsDone()
    {
        var index = _taskList.SelectedIndex;
        if (index < 0) return;
        var task = _service.GetAll()[index];
        _service.SetDone(task.Id, true);
        RefreshList();
    }

    private void DeleteSelected()
    {
        var index = _taskList.SelectedIndex;
        if (index < 0) return;
        var task = _service.GetAll()[index];
        _service.Delete(task.Id);
        RefreshList();
    }
}
