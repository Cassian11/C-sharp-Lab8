using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace WpfApplication {
        public class PiesRecord : ViewModelBase {
                private int _piesID;
                public int PiesID {
                        get {
                                return _piesID;
                        }
                        set {
                                _piesID = value;
                                OnPropertyChanged("PiesID");
                        }
                }
                private string _imie = "";
                public string Imie {
                        get {
                                return _imie;
                        }
                        set {
                                _imie = value;
                                OnPropertyChanged("Imie");
                        }
                }
                private double _waga;
                public double Waga {
                        get {
                                return _waga;
                        }
                        set {
                                _waga = value;
                                OnPropertyChanged("Waga");
                        }
                }

                private ObservableCollection<PiesRecord> _psyRecords;
                public ObservableCollection<PiesRecord> PsyRecords {
                        get {
                                return _psyRecords;
                        }
                        set {
                                _psyRecords = value;
                                OnPropertyChanged("PsyRecords");
                        }
                }
                private void PsyRecords_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
                        OnPropertyChanged("PsyRecords");
                }
        }
}
