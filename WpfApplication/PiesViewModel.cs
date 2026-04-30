using Domain;
using Interfaces;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace WpfApplication {
        public class PiesViewModel : ViewModelBase {
                private IPiesRepository _repository;
                private Pies _piesEntity = null;
                public PiesRecord PiesRecord { get; set; }
                private ICommand _deleteCommand;
                private ICommand _editCommand;
                private ICommand _saveCommand;
                private ICommand _resetCommand;

                public PiesViewModel(IPiesRepository repository) {
                        _piesEntity = new Pies();
                        _repository = repository;
                        PiesRecord = new PiesRecord();
                        GetAll();
                }

                public async Task GetAll()
                {
                    try
                    {
                        var data = await _repository.GetAll();

                        PiesRecord.PsyRecords = new ObservableCollection<PiesRecord>(
                            data.Select(p => new PiesRecord
                            {
                                PiesID = p.PiesID,
                                Imie = p.Imie,
                                Waga = p.Waga
                            })
                        );
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Błąd podczas pobierania danych: " + ex.Message);
                    }
                }

                public ICommand DeleteCommand {
                                get {
                                        if(_deleteCommand == null)
                                                _deleteCommand = new RelayCommand(param => DeletePies((int)param), null);
                                        return _deleteCommand;
                                }
                        }
                public void DeletePies(int id) {
                        if(MessageBox.Show("Czy na pewno chcesz usunac ten rekord?", "Schronisko", MessageBoxButton.YesNo)
                                == MessageBoxResult.Yes) {
                                try {
                                        _repository.Delete(id);
                                        MessageBox.Show("Rekord zostal pomyslnie usuniety");
                                } catch(Exception ex) {
                                        MessageBox.Show("Błąd podczas usuwania" + ex.InnerException);
                                } finally {
                                        GetAll();
                                }
                        }
                }

                public ICommand EditCommand {
                        get {
                                if(_editCommand == null)
                                        _editCommand = new RelayCommand(param => EditPies((int)param), null);
                                return _editCommand;
                        }
                }
        public async Task EditPies(int id)
        {
            try
            {
                var model = await _repository.GetByID(id);

                if (model != null)
                {
                    PiesRecord.PiesID = model.PiesID;
                    PiesRecord.Imie = model.Imie;
                    PiesRecord.Waga = model.Waga;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd podczas edycji: " + ex.Message);
            }
        }

        public ICommand SaveCommand {
                        get {
                                if(_saveCommand == null)
                                        _saveCommand = new RelayCommand(param => SaveData(), null);
                                return _saveCommand;
                        }
                }
                public void SaveData() {
                        if(PiesRecord != null) {
                                _piesEntity.PiesID = PiesRecord.PiesID;
                                _piesEntity.Imie = PiesRecord.Imie;
                                _piesEntity.Waga = PiesRecord.Waga;

                                try {
                                        if(PiesRecord.PiesID <= 0) {
                                                _repository.Add(_piesEntity);
                                                MessageBox.Show("Nowy rekord zostal pomyslnie zapisany");
                                        } else {
                                                _piesEntity.PiesID = PiesRecord.PiesID;
                                                _repository.Update(_piesEntity);
                                                MessageBox.Show("Rekord zostal pomyslnie zaktualizowany");
                                        }
                                } catch(Exception ex) {
                                        MessageBox.Show("Blsd podczas zapisywania" + ex.InnerException);
                                } finally {
                                        GetAll();
                                        ResetData();
                                }
                        }
                }

                public ICommand ResetCommand {
                        get {
                                if(_resetCommand == null)
                                        _resetCommand = new RelayCommand(param => ResetData(), null);
                                return _resetCommand;
                        }
                }
                public void ResetData() {
                        PiesRecord.PiesID = 0;
                        PiesRecord.Imie = string.Empty;
                        PiesRecord.Waga = 0;
                }
        }
}
