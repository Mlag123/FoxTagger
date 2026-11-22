using System;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using kohya_ss_workspace_WPFver.Ai;
using kohya_ss_workspace_WPFver.Logic;
using MahApps.Metro.Controls;
using Microsoft.Win32;
using Point = System.Windows.Point;


namespace kohya_ss_workspace_WPFver;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : MetroWindow
{
    private string _videoPath;
    private double _seconds = 0;
    private ImageSaver _imageSaver;
    private bool _isDragging = false;
    private Point _startPoint;
    private FrameExtractor _frameExtractor;
    private string _imagesFolderPath;
    private ImageWork _currentImageWork;
    private CropManager _cropManager;
    private MainViewModel _viewModel;
    private const string DefaultResolution = "512";
    private ImageWork _selectedImageWork;
    private bool _isUpdatingFromList = false;
    private double _sliderZero = 0;


    [DllImport("kernel32.dll")]
    static extern bool AllocConsole();

    public MainWindow()
    {
        RenderOptions.ProcessRenderMode = RenderMode.Default;
#if DEBUG
        //  AllocConsole();
#endif
        InitializeComponent();
        PreInit();


    }


    private void PreInit()
    {
        _viewModel = new MainViewModel();
        DataContext = _viewModel;
        SizeChanged += (s, e) => { };
    }






}