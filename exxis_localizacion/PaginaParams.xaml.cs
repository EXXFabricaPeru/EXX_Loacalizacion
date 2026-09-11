using exxis_localizacion.datasource;
using exxis_localizacion.entidades;
using exxis_localizacion.util;
using ExxisBibliotecaClases.entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Threading;

namespace exxis_localizacion
{
    /// <summary>
    /// Lógica de interacción para PaginaParams.xaml
    /// </summary>
    public partial class PaginaParams : Page, INotifyPropertyChanged
    {
        private static log4net.ILog logger = log4net.LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType.Name);

        public event PropertyChangedEventHandler PropertyChanged;
        private string _nombreSociedad = "";
        public String NombreSociedad
        {
            get { return _nombreSociedad; }
            set
            {
                _nombreSociedad = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("NombreSociedad"));
            }
        }
        private List<SB1Package> _listaPaquetes = new List<SB1Package>();
        public List<SB1Package> ListaPaquetes
        {
            get { return _listaPaquetes; }
            set
            {
                _listaPaquetes = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ListaPaquetes"));
            }
        }
        private bool _listo;
        public bool Listo
        {
            get { return _listo; }
            set
            {
                _listo = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Listo"));
            }
        }
        private MainWindow _frmPrincipal;

        public PaginaParams(MainWindow pFrmPrincipal)
        {
            DataContext = this;
            _frmPrincipal = pFrmPrincipal;
            InitializeComponent();
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                Validar();
                foreach (SB1Package pqt in ListaPaquetes)
                {
                    if (pqt.ListaTablas == null)
                        throw new Exception("La plantilla Tablas de Usuario está mal configurado.");
                    if (pqt.ListaCampos == null)
                        throw new Exception( "La plantilla Campos de Usuario está mal configurado.");
                    if (pqt.ListaObjetos == null)
                        throw new Exception("La plantilla Objetos de Usuario está mal configurado.");
                    if (pqt.ListaDatosObjetos == null)
                        throw new Exception("La plantilla Datos Objetos está mal configurado.");
                    if (pqt.ListaDatosTablas == null)
                        throw new Exception("La plantilla Datos Tablas está mal configurado.");
                    if (pqt.ListaCategorias == null)
                        throw new Exception("La plantilla Gestor Consultas pestaña 'QueryCategories' está mal configurado.");
                    if (pqt.ListaConsultasUsuario == null)
                        throw new Exception("La plantilla Gestor Consultas pestaña 'UserQueries' está mal configurado.");
                    if (pqt.ListaBusquedasFormateadas == null)
                        throw new Exception("La plantilla Gestor Consultas pestaña 'FormattedSearches' está mal configurado.");
                    //if (paquete.ListaFormatoElectronicos == null)
                    //    MessageBox.Show("La plantilla de Tablas está mal configurado.");
                    //if (paquete.ListaCrystals == null)
                    //    MessageBox.Show("La plantilla de Tablas está mal configurado.");
                    if (pqt.ListaScriptsNew == null)
                        throw new Exception("La plantilla de Scripts está mal configurado.");

                    pqt.ListaTablas = pqt.ListaTablas.Where(x => x.Check).ToList();
                    pqt.ListaCampos = pqt.ListaCampos.Where(x => x.Check).ToList();
                    pqt.ListaObjetos = pqt.ListaObjetos.Where(x => x.Check).ToList();
                    pqt.ListaDatosObjetos = pqt.ListaDatosObjetos.Where(x => x.Check).ToList();
                    pqt.ListaCategorias = pqt.ListaCategorias.Where(x => x.Check).ToList();
                    pqt.ListaConsultasUsuario = pqt.ListaConsultasUsuario.Where(x => x.Check).ToList();
                    pqt.ListaBusquedasFormateadas = pqt.ListaBusquedasFormateadas.Where(x => x.Check).ToList();
                    pqt.ListaFormatoElectronicos = pqt.ListaFormatoElectronicos.Where(x => x.Check).ToList();
                    pqt.ListaCrystals = pqt.ListaCrystals.Where(x => x.Check).ToList();
                    pqt.ListaScriptsNew = pqt.ListaScriptsNew.Where(x => x.Check).ToList();
                    //pqt.ListaScripts = pqt.ListaScripts.Where(x => x.Check).ToList();
                }

                _frmPrincipal.PagEjecucion.Iniciar(ListaPaquetes);
            }
            catch (Exception ex)
            {
                logger.Error($"Button_Click_1: {ex.Message}");
                System.Windows.MessageBox.Show(_frmPrincipal, ex.Message, "Parámetros", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Validar()
        {

        }
        public string Mostrar(List<SB1Package> listaPaquetes)
        {
            string obsservacion = string.Empty;
            try
            {
                Thread T = new Thread(new ThreadStart(() =>
                {
                    ListaPaquetes = listaPaquetes;
                    string companyName = _frmPrincipal.SB1DataAccess.SB1Company.CompanyName;
                    string companyBD = _frmPrincipal.SB1DataAccess.SB1Company.CompanyDB;
                    NombreSociedad = $"{companyName} ({companyBD})";


                    foreach (SB1Package pqt in ListaPaquetes)
                    {
                        pqt.Descargar(GetBDType(), _frmPrincipal.SB1DataAccess.SB1Company);
                        logger.Debug($"Mostrar: descargando paquete = {pqt.Nombre}");
                    }

                    //Verificar que hayan cargado todos los paquetes
                    System.Timers.Timer t = new System.Timers.Timer(500);
                    t.Elapsed += new System.Timers.ElapsedEventHandler((object obj, System.Timers.ElapsedEventArgs args) =>
                    {
                        if (ListaPaquetes == null || ListaPaquetes.Count == 0)
                        {
                            Listo = false;
                        }
                        bool listo = true;
                        foreach (SB1Package sb1p in ListaPaquetes)
                        {
                            if (!sb1p.Listo)
                            {
                                listo = false;
                                break;
                            }
                        }
                        if (listo)
                        {
                            t.Stop();
                            t.Dispose();
                        }
                        Listo = listo;
                    });
                    t.Start();

                    Thread.Sleep(4000);

                    foreach (SB1Package pqt in ListaPaquetes)
                    {
                        if (pqt.ListaTablas == null)
                        {
                            obsservacion = "La plantilla Tablas de Usuario está mal configurado.";
                        }
                        if (pqt.ListaCampos == null)
                            obsservacion = "La plantilla Campos de Usuario está mal configurado.";
                        if (pqt.ListaObjetos == null)
                            obsservacion = "La plantilla Objetos de Usuario está mal configurado.";
                        if (pqt.ListaDatosObjetos == null)
                            obsservacion = "La plantilla Datos Objetos está mal configurado.";
                        if (pqt.ListaDatosTablas == null)
                            obsservacion = "La plantilla Datos Tablas está mal configurado.";
                        if (pqt.ListaCategorias == null)
                            obsservacion = "La plantilla Gestor Consultas pestaña 'QueryCategories' está mal configurado.";
                        if (pqt.ListaConsultasUsuario == null)
                            obsservacion = "La plantilla Gestor Consultas pestaña 'UserQueries' está mal configurado.";
                        if (pqt.ListaBusquedasFormateadas == null)
                            obsservacion = "La plantilla Gestor Consultas pestaña 'FormattedSearches' está mal configurado.";
                        //if (paquete.ListaFormatoElectronicos == null)
                        //    MessageBox.Show("La plantilla de Tablas está mal configurado.");
                        //if (paquete.ListaCrystals == null)
                        //    MessageBox.Show("La plantilla de Tablas está mal configurado.");
                        if (pqt.ListaScriptsNew == null)
                            obsservacion = "La plantilla de Scripts está mal configurado.";
                    }

                    this.Dispatcher.Invoke(() =>
                    {
                        _frmPrincipal.Content = this;
                    });
                }));
                T.Start();
                return obsservacion;
            }
            catch (Exception ex)
            {
                throw ex;
            }
           
        }

        private string GetBDType()
        {
            return _frmPrincipal.SB1DataAccess.SB1Company.DbServerType == SAPbobsCOM.BoDataServerTypes.dst_HANADB ? "HANA" : "MSSQL";
        }
    }
}
