using DashBoardAppRR34.Models;
using System.Configuration;
using System.Data;
using System.Windows;

namespace DashBoardAppRR34
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static DashboardDb34Context context = new DashboardDb34Context();
    }

}
