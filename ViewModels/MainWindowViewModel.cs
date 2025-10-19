using System;
using System.Collections.ObjectModel;
using System.Linq;
using MaterialDesignThemes.Wpf;
using Prism.Commands;
using Prism.Mvvm;
using 简易便签.Models;
using 简易便签.Services;

namespace 简易便签.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly DatabaseService _databaseService;
        private string _title = "简易便签";
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }
        private bool _isTopMost = false;
        public bool IsTopMost
        {
            get => _isTopMost;
            set => SetProperty(ref _isTopMost, value);
        }
        private ObservableCollection<NoteModel> _notes;
        public ObservableCollection<NoteModel> Notes
        {
            get => _notes;
            set => SetProperty(ref _notes, value);
        }
        private NoteModel _selectedNote;
        public NoteModel SelectedNote
        {
            get => _selectedNote;
            set
            {
                SetProperty(ref _selectedNote, value);
                _databaseService.UpdateNote(_selectedNote.Id, _selectedNote);
            }
        }
        private DelegateCommand<Guid?> _switchCommand;
        public DelegateCommand<Guid?> SwitchCommand
        {
            get => _switchCommand;
            set => SetProperty(ref _switchCommand, value);
        }
        private DelegateCommand _addCommand;
        public DelegateCommand AddCommand
        {
            get => _addCommand;
            set => SetProperty(ref _addCommand, value);
        }
        private DelegateCommand _removeCommand;
        public DelegateCommand RemoveCommand
        {
            get => _removeCommand;
            set => SetProperty(ref _removeCommand, value);
        }
        private DelegateCommand _pinCommand;
        public DelegateCommand PinCommand
        {
            get => _pinCommand;
            set => SetProperty(ref _pinCommand, value);
        }
        public MainWindowViewModel()
        {
            _databaseService = new DatabaseService();
            LoadNotes();
            SwitchCommand = new DelegateCommand<Guid?>(SwitchNotes);
            AddCommand = new DelegateCommand(AddNote);
            RemoveCommand = new DelegateCommand(RemoveNote);
            PinCommand = new DelegateCommand(PinToTop);
        }
        /// <summary>
        /// 加载notes
        /// </summary>
        private void LoadNotes()
        {
            Notes = _databaseService.LoadNotes();
            if (Notes.Count > 0)
            {
                SelectedNote = Notes[0];
            }
        }
        /// <summary>
        /// 切换notes
        /// </summary>
        /// <param name="id"></param>
        private void SwitchNotes(Guid? id)
        {
            SelectedNote = Notes.FirstOrDefault(c => c.Id == id);
        }
        /// <summary>
        /// 添加note
        /// </summary>
        private void AddNote()
        {
            _databaseService.AddNote(new NoteModel
            {
                Id = Guid.NewGuid(),
                Name = "未定义便签",
                Content = "双击进入或退出编辑模式",
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            });
            LoadNotes();
        }
        /// <summary>
        /// 删除note
        /// </summary>
        private void RemoveNote()
        {
            _databaseService.RemoveNote(SelectedNote.Id);
            LoadNotes();
        }
        /// <summary>
        /// 置顶悬浮
        /// </summary>
        private void PinToTop()
        {
            IsTopMost = !IsTopMost;
        }
    }
}