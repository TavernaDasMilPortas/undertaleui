// Educational UI Toolkit reconstruction. No Undertale code or extracted art.
// Runtime for Unity 2022.3+ / Unity 6. Not compile-tested in the Unity Editor; validate after importing.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace UndertaleEducationUI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class UndertaleUIController : MonoBehaviour
    {
        public enum DemoScreen { Battle, Inventory, Status, Cell }
        private enum BattleMode { Commands, Act, Items, Mercy, Ended }
        private enum ItemKind { Food, Weapon, Armor }

        [Header("Demo")]
        [SerializeField] private DemoScreen initialScreen = DemoScreen.Battle;
        [SerializeField] private bool showHelpOnStart = false;

        private sealed class InventoryEntry
        {
            public string Name;
            public string Info;
            public ItemKind Kind;
            public int Value;
            public InventoryEntry(string name, string info, ItemKind kind, int value)
            { Name = name; Info = info; Kind = kind; Value = value; }
        }

        private readonly List<InventoryEntry> _inventory = new List<InventoryEntry>();
        private readonly Button[] _commands = new Button[4];
        private readonly Button[] _choices = new Button[4];
        private readonly Button[] _items = new Button[8];
        private readonly string[] _commandIds = { "fight", "act", "item", "mercy" };
        private readonly string[] _actionLabels = { "USE", "INFO", "DROP" };
        private readonly List<string> _battleChoices = new List<string>();
        private VisualElement _root, _battleScreen, _worldScreen, _battleChoicesArea, _hpFill;
        private VisualElement _inventoryView, _statusView, _cellView, _infoView, _help;
        private VisualElement _battleHeart, _inventoryHeart, _menuHeart;
        private Label _battleMessage, _battleHp, _miniHp, _miniGold, _statHp, _statAtDf, _statWeapon, _statArmor, _statGold, _infoMessage;
        private Button _tabItem, _tabStat, _tabCell, _actionUse, _actionInfo, _actionDrop;
        private Button _infoBack, _shortcutBattle, _shortcutInventory, _shortcutStatus;
        private DemoScreen _currentScreen;
        private BattleMode _battleMode;
        private int _selectedCommand, _selectedChoice, _selectedItem, _selectedAction;
        private int _hp = 16, _maxHp = 20, _gold = 7, _enemyHp = 12, _friendliness;
        private int _attack, _defense;
        private string _weapon = "Stick", _armor = "Bandage";
        private bool _itemInfoVisible, _helpVisible, _battleOver;

        private static readonly KeyCode[] PolledKeys =
        {
            KeyCode.F1, KeyCode.F2, KeyCode.F3, KeyCode.F4,
            KeyCode.Z, KeyCode.Return, KeyCode.KeypadEnter, KeyCode.Space,
            KeyCode.X, KeyCode.Escape, KeyCode.Backspace,
            KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.LeftArrow, KeyCode.RightArrow
        };

        private void OnEnable()
        {
            var document = GetComponent<UIDocument>();
            _root = document != null ? document.rootVisualElement : null;
            if (_root == null) { Debug.LogError("UndertaleUI: UIDocument missing UXML."); return; }
            _root.focusable = true;
            FindElements();
            DisableButtonFocus();
            WireButtons();
            _root.RegisterCallback<NavigationMoveEvent>(OnNavigationBlocked, TrickleDown.TrickleDown);
            _root.RegisterCallback<NavigationSubmitEvent>(OnNavigationBlocked, TrickleDown.TrickleDown);
            _root.RegisterCallback<NavigationCancelEvent>(OnNavigationBlocked, TrickleDown.TrickleDown);
            ResetDemo();
            SetScreen(initialScreen);
            _helpVisible = showHelpOnStart;
            ApplyHelpVisibility();
            _root.schedule.Execute(() => _root.Focus()).ExecuteLater(100);
        }

        private void OnDisable()
        {
            if (_root == null) return;
            _root.UnregisterCallback<NavigationMoveEvent>(OnNavigationBlocked, TrickleDown.TrickleDown);
            _root.UnregisterCallback<NavigationSubmitEvent>(OnNavigationBlocked, TrickleDown.TrickleDown);
            _root.UnregisterCallback<NavigationCancelEvent>(OnNavigationBlocked, TrickleDown.TrickleDown);
        }

        private void Update()
        {
            if (_root == null) return;
            for (int i = 0; i < PolledKeys.Length; i++)
            {
                if (Input.GetKeyDown(PolledKeys[i]))
                {
                    HandleKey(PolledKeys[i]);
                }
            }
        }

        private static void OnNavigationBlocked(NavigationEventBase<NavigationMoveEvent> evt) => evt.StopPropagation();
        private static void OnNavigationBlocked(NavigationEventBase<NavigationSubmitEvent> evt) => evt.StopPropagation();
        private static void OnNavigationBlocked(NavigationEventBase<NavigationCancelEvent> evt) => evt.StopPropagation();

        private T Find<T>(string name) where T : VisualElement
        {
            T result = _root.Q<T>(name);
            if (result == null) Debug.LogError("UndertaleUI: missing UXML element " + name);
            return result;
        }

        private void FindElements()
        {
            _battleScreen = Find<VisualElement>("battle-screen");
            _worldScreen = Find<VisualElement>("overworld-screen");
            _battleChoicesArea = Find<VisualElement>("battle-choice-area");
            _battleMessage = Find<Label>("battle-message");
            _battleHp = Find<Label>("battle-hp-values");
            _hpFill = Find<VisualElement>("hp-fill");
            _miniHp = Find<Label>("mini-hp");
            _miniGold = Find<Label>("mini-gold");
            _statHp = Find<Label>("stat-hp-lv");
            _statAtDf = Find<Label>("stat-at-df");
            _statWeapon = Find<Label>("stat-weapon");
            _statArmor = Find<Label>("stat-armor");
            _statGold = Find<Label>("stat-gold");
            _infoMessage = Find<Label>("item-info-message");
            _inventoryView = Find<VisualElement>("inventory-view");
            _statusView = Find<VisualElement>("status-view");
            _cellView = Find<VisualElement>("cell-view");
            _infoView = Find<VisualElement>("item-info-view");
            _help = Find<VisualElement>("demo-help");
            _battleHeart = Find<VisualElement>("battle-heart");
            _inventoryHeart = Find<VisualElement>("inventory-heart");
            _menuHeart = Find<VisualElement>("menu-heart");
            _tabItem = Find<Button>("tab-item");
            _tabStat = Find<Button>("tab-stat");
            _tabCell = Find<Button>("tab-cell");
            _actionUse = Find<Button>("action-use");
            _actionInfo = Find<Button>("action-info");
            _actionDrop = Find<Button>("action-drop");
            _infoBack = Find<Button>("action-info-back");
            _shortcutBattle = Find<Button>("shortcut-battle");
            _shortcutInventory = Find<Button>("shortcut-inventory");
            _shortcutStatus = Find<Button>("shortcut-status");
            for (int i = 0; i < 4; i++)
            {
                _commands[i] = Find<Button>("cmd-" + _commandIds[i]);
                _choices[i] = Find<Button>("choice-" + i);
            }
            for (int i = 0; i < 8; i++) _items[i] = Find<Button>("inv-" + i);
        }

        private void DisableButtonFocus()
        {
            SetFocusableFalse(_tabItem);
            SetFocusableFalse(_tabStat);
            SetFocusableFalse(_tabCell);
            SetFocusableFalse(_actionUse);
            SetFocusableFalse(_actionInfo);
            SetFocusableFalse(_actionDrop);
            SetFocusableFalse(_infoBack);
            SetFocusableFalse(_shortcutBattle);
            SetFocusableFalse(_shortcutInventory);
            SetFocusableFalse(_shortcutStatus);
            for (int i = 0; i < _commands.Length; i++) SetFocusableFalse(_commands[i]);
            for (int i = 0; i < _choices.Length; i++) SetFocusableFalse(_choices[i]);
            for (int i = 0; i < _items.Length; i++) SetFocusableFalse(_items[i]);
        }

        private static void SetFocusableFalse(Button button)
        {
            if (button != null) button.focusable = false;
        }

        private void WireButtons()
        {
            for (int i = 0; i < _commands.Length; ++i)
            {
                int index = i;
                _commands[i].clicked += () => OnBattleCommand(index);
            }
            for (int i = 0; i < _choices.Length; ++i)
            {
                int index = i;
                _choices[i].clicked += () => OnBattleChoice(index);
            }
            for (int i = 0; i < _items.Length; ++i)
            {
                int index = i;
                _items[i].clicked += () => { _selectedItem = index; RefreshInventory(); };
            }
            _tabItem.clicked += () => SetScreen(DemoScreen.Inventory);
            _tabStat.clicked += () => SetScreen(DemoScreen.Status);
            _tabCell.clicked += () => SetScreen(DemoScreen.Cell);
            _actionUse.clicked += () => ExecuteInventoryAction(0);
            _actionInfo.clicked += () => ExecuteInventoryAction(1);
            _actionDrop.clicked += () => ExecuteInventoryAction(2);
            _infoBack.clicked += CloseInfo;
            _shortcutBattle.clicked += () => SetScreen(DemoScreen.Battle);
            _shortcutInventory.clicked += () => SetScreen(DemoScreen.Inventory);
            _shortcutStatus.clicked += () => SetScreen(DemoScreen.Status);
        }

        private void ResetDemo()
        {
            _inventory.Clear();
            _inventory.Add(new InventoryEntry("Monster Candy", "Restores 10 HP.", ItemKind.Food, 10));
            _inventory.Add(new InventoryEntry("Spider Donut", "Restores 12 HP.", ItemKind.Food, 12));
            _inventory.Add(new InventoryEntry("Faded Ribbon", "Armor. Raises DF by 3.", ItemKind.Armor, 3));
            _inventory.Add(new InventoryEntry("Bandage", "Restores 10 HP.", ItemKind.Food, 10));
            _hp = 16; _maxHp = 20; _gold = 7; _enemyHp = 12; _friendliness = 0;
            _selectedItem = 0; _selectedAction = 0;
            _weapon = "Stick"; _armor = "Bandage"; _attack = 0; _defense = 0;
            _battleMode = BattleMode.Commands; _battleOver = false; _selectedCommand = 0;
            _battleMessage.text = "* A training dummy blocks your path.";
            RefreshStats(); RefreshInventory(); RefreshBattle();
        }

        public void SetScreen(DemoScreen screen)
        {
            _currentScreen = screen;
            Show(_battleScreen, screen == DemoScreen.Battle);
            Show(_worldScreen, screen != DemoScreen.Battle);
            _itemInfoVisible = false;
            Show(_inventoryView, screen == DemoScreen.Inventory);
            Show(_statusView, screen == DemoScreen.Status);
            Show(_cellView, screen == DemoScreen.Cell);
            Show(_infoView, false);
            _tabItem.EnableInClassList("selected-tab", screen == DemoScreen.Inventory);
            _tabStat.EnableInClassList("selected-tab", screen == DemoScreen.Status);
            _tabCell.EnableInClassList("selected-tab", screen == DemoScreen.Cell);
            _menuHeart.style.top = screen == DemoScreen.Inventory ? 34 : screen == DemoScreen.Status ? 109 : 184;
            RefreshStats(); RefreshInventory(); RefreshBattle();
            _root.Focus();
        }

        private static void Show(VisualElement element, bool show)
        { if (element != null) element.style.display = show ? DisplayStyle.Flex : DisplayStyle.None; }

        private void RefreshStats()
        {
            _hp = Mathf.Clamp(_hp, 0, _maxHp);
            _battleHp.text = _hp + " / " + _maxHp;
            _hpFill.style.width = Length.Percent(_maxHp == 0 ? 0 : _hp * 100f / _maxHp);
            _miniHp.text = "HP " + _hp + "/" + _maxHp;
            _miniGold.text = "G " + _gold;
            _statHp.text = "LV 1      HP " + _hp + "/" + _maxHp;
            _statAtDf.text = "AT 0 (" + _attack + ")    DF 0 (" + _defense + ")";
            _statWeapon.text = "WEAPON: " + _weapon;
            _statArmor.text = "ARMOR: " + _armor;
            _statGold.text = "GOLD: " + _gold;
        }

        private void RefreshInventory()
        {
            if (_inventory.Count == 0) _selectedItem = 0;
            else _selectedItem = Mathf.Clamp(_selectedItem, 0, _inventory.Count - 1);
            for (int i = 0; i < 8; ++i)
            {
                bool contains = i < _inventory.Count;
                _items[i].text = contains ? _inventory[i].Name : "";
                _items[i].EnableInClassList("selected-item", contains && i == _selectedItem);
                _items[i].SetEnabled(contains);
            }
            Show(_inventoryHeart, _inventory.Count > 0);
            _inventoryHeart.style.top = 71 + _selectedItem * 67;
            _actionUse.EnableInClassList("selected-action", _selectedAction == 0);
            _actionInfo.EnableInClassList("selected-action", _selectedAction == 1);
            _actionDrop.EnableInClassList("selected-action", _selectedAction == 2);
        }

        private void RefreshBattle()
        {
            for (int i = 0; i < _commands.Length; ++i)
            {
                var tex = Resources.Load<Texture2D>("UndertaleUI/buttons/" + _commandIds[i] +
                    (i == _selectedCommand ? "_selected" : "_idle"));
                if (tex != null) _commands[i].style.backgroundImage = new StyleBackground(tex);
            }
            bool submenu = _battleMode == BattleMode.Act || _battleMode == BattleMode.Items || _battleMode == BattleMode.Mercy;
            Show(_battleMessage, !submenu);
            Show(_battleChoicesArea, submenu);
            _battleHeart.style.top = 12 + _selectedChoice * 58;
            for (int i = 0; i < 4; i++)
            {
                bool available = submenu && i < _battleChoices.Count;
                Show(_choices[i], available);
                if (available)
                {
                    _choices[i].text = "* " + _battleChoices[i];
                    _choices[i].EnableInClassList("selected-choice", i == _selectedChoice);
                }
            }
        }

        private void OnBattleCommand(int index)
        {
            if (_currentScreen != DemoScreen.Battle) return;
            if (_battleOver) { ResetDemo(); return; }
            _selectedCommand = Mathf.Clamp(index, 0, 3);
            _selectedChoice = 0;
            _battleChoices.Clear();
            switch (_selectedCommand)
            {
                case 0:
                    _battleMode = BattleMode.Commands;
                    _enemyHp -= 4 + _attack;
                    if (_enemyHp <= 0) FinishBattle("* The training dummy was defeated!\n* You won!");
                    else { _battleMessage.text = "* You attacked the training dummy.\n* It shakes but stays standing."; EnemyReply(); }
                    break;
                case 1:
                    _battleMode = BattleMode.Act;
                    _battleChoices.AddRange(new[] { "Check", "Talk", "Compliment" });
                    break;
                case 2:
                    _battleMode = BattleMode.Items;
                    foreach (var item in _inventory)
                    {
                        if (_battleChoices.Count == 4) break;
                        _battleChoices.Add(item.Name);
                    }
                    if (_battleChoices.Count == 0) { _battleMode = BattleMode.Commands; _battleMessage.text = "* You have no items."; }
                    break;
                case 3:
                    _battleMode = BattleMode.Mercy;
                    _battleChoices.AddRange(new[] { "Spare", "Flee" });
                    break;
            }
            RefreshBattle();
        }

        private void OnBattleChoice(int index)
        {
            if (_currentScreen != DemoScreen.Battle || index >= _battleChoices.Count || index < 0) return;
            _selectedChoice = index;
            switch (_battleMode)
            {
                case BattleMode.Act:
                    if (index == 0) _battleMessage.text = "* Training Dummy - AT 0 DF 0.\n* A friendly practice opponent.";
                    else if (index == 1) { _friendliness++; _battleMessage.text = "* You talked to the dummy.\n* It listened carefully."; }
                    else { _friendliness += 2; _battleMessage.text = "* You complimented the dummy.\n* It looks pleased!"; }
                    if (index != 0) EnemyReply();
                    break;
                case BattleMode.Items:
                    if (index < _inventory.Count)
                    {
                        UseItem(index, true);
                        EnemyReply();
                    }
                    break;
                case BattleMode.Mercy:
                    if (index == 1) FinishBattle("* You escaped safely.");
                    else if (_friendliness >= 2) FinishBattle("* You spared the training dummy.\n* You won without fighting!");
                    else _battleMessage.text = "* The training dummy isn't ready\n  to be spared yet.";
                    break;
            }
            if (!_battleOver) _battleMode = BattleMode.Commands;
            RefreshBattle();
        }

        private void EnemyReply()
        {
            _hp = Mathf.Max(0, _hp - 2);
            RefreshStats();
            if (_hp <= 0) FinishBattle("* You ran out of HP.\n* Press Z to restart the demo.");
        }

        private void FinishBattle(string text)
        {
            _battleOver = true;
            _battleMode = BattleMode.Ended;
            _battleMessage.text = text;
            RefreshBattle();
        }

        private void UseItem(int index, bool inBattle)
        {
            if (index < 0 || index >= _inventory.Count) return;
            var entry = _inventory[index];
            string result;
            switch (entry.Kind)
            {
                case ItemKind.Food:
                    int before = _hp;
                    _hp = Mathf.Min(_maxHp, _hp + entry.Value);
                    result = "* You ate " + entry.Name + ".\n* Recovered " + (_hp - before) + " HP.";
                    _inventory.RemoveAt(index);
                    break;
                case ItemKind.Weapon:
                    _weapon = entry.Name; _attack = entry.Value;
                    result = "* Equipped " + entry.Name + ".";
                    _inventory.RemoveAt(index);
                    break;
                default:
                    _armor = entry.Name; _defense = entry.Value;
                    result = "* Equipped " + entry.Name + ".";
                    _inventory.RemoveAt(index);
                    break;
            }
            _selectedItem = Mathf.Clamp(_selectedItem, 0, Mathf.Max(_inventory.Count - 1, 0));
            _battleMessage.text = result;
            RefreshStats(); RefreshInventory();
            if (!inBattle) { _infoMessage.text = result; OpenInfo(); }
        }

        private void ExecuteInventoryAction(int action)
        {
            if (_currentScreen != DemoScreen.Inventory || _itemInfoVisible || _inventory.Count == 0) return;
            _selectedAction = action;
            var entry = _inventory[_selectedItem];
            if (action == 0) UseItem(_selectedItem, false);
            else if (action == 1)
            {
                _infoMessage.text = "* " + entry.Name + "\n* " + entry.Info;
                OpenInfo();
            }
            else
            {
                string dropped = entry.Name;
                _inventory.RemoveAt(_selectedItem);
                _selectedItem = Mathf.Clamp(_selectedItem, 0, Mathf.Max(0, _inventory.Count - 1));
                _infoMessage.text = "* Dropped " + dropped + ".";
                OpenInfo();
            }
            RefreshInventory();
        }

        private void OpenInfo()
        {
            _itemInfoVisible = true;
            Show(_infoView, true);
            Show(_inventoryView, false);
        }
        private void CloseInfo()
        {
            _itemInfoVisible = false;
            Show(_infoView, false);
            Show(_inventoryView, true);
            _root.Focus();
        }

        private void ApplyHelpVisibility() => Show(_help, _helpVisible);

        public void HandleKey(KeyCode k)
        {
            if (k == KeyCode.F1) { _helpVisible = !_helpVisible; ApplyHelpVisibility(); return; }
            if (k == KeyCode.F2) { SetScreen(DemoScreen.Battle); return; }
            if (k == KeyCode.F3) { SetScreen(DemoScreen.Inventory); return; }
            if (k == KeyCode.F4) { SetScreen(DemoScreen.Status); return; }
            bool confirm = k == KeyCode.Z || k == KeyCode.Return || k == KeyCode.KeypadEnter || k == KeyCode.Space;
            bool cancel = k == KeyCode.X || k == KeyCode.Escape || k == KeyCode.Backspace;
            bool vertical = k == KeyCode.UpArrow || k == KeyCode.DownArrow;
            bool horizontal = k == KeyCode.LeftArrow || k == KeyCode.RightArrow;
            int delta = (k == KeyCode.DownArrow || k == KeyCode.RightArrow) ? 1 : -1;
            if (_currentScreen == DemoScreen.Battle)
            {
                if (cancel) { if (_battleMode != BattleMode.Commands && !_battleOver) { _battleMode = BattleMode.Commands; RefreshBattle(); } else SetScreen(DemoScreen.Inventory); }
                else if (_battleOver && confirm) ResetDemo();
                else if (_battleMode == BattleMode.Commands)
                {
                    if (horizontal) { _selectedCommand = (_selectedCommand + delta + 4) % 4; RefreshBattle(); }
                    else if (confirm) OnBattleCommand(_selectedCommand);
                }
                else
                {
                    if (vertical || horizontal) { _selectedChoice = (_selectedChoice + delta + _battleChoices.Count) % Mathf.Max(1, _battleChoices.Count); RefreshBattle(); }
                    else if (confirm) OnBattleChoice(_selectedChoice);
                }
            }
            else if (_currentScreen == DemoScreen.Inventory)
            {
                if (cancel) { if (_itemInfoVisible) CloseInfo(); else SetScreen(DemoScreen.Battle); }
                else if (!_itemInfoVisible && vertical && _inventory.Count > 0) { _selectedItem = (_selectedItem + delta + _inventory.Count) % _inventory.Count; RefreshInventory(); }
                else if (!_itemInfoVisible && horizontal) { _selectedAction = (_selectedAction + delta + 3) % 3; RefreshInventory(); }
                else if (confirm) { if (_itemInfoVisible) CloseInfo(); else ExecuteInventoryAction(_selectedAction); }
            }
            else
            {
                if (cancel) SetScreen(DemoScreen.Inventory);
                else if (horizontal || vertical) SetScreen(_currentScreen == DemoScreen.Status ? DemoScreen.Inventory : DemoScreen.Status);
            }
        }
    }
}
