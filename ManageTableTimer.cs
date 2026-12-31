using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Pool_Club_ControlProject.ManageTableTimer;

namespace Pool_Club_ControlProject
{
    public partial class ManageTableTimer : UserControl
    {
        public class ManageTableTimerEventArgs : EventArgs
        {
            public enTimeStatus TimeStatus;
            public TimeSpan TimeConsumed;
            public double TotalSeconds;
            public double HourlyRate;
            public double TotalFees;
            public ManageTableTimerEventArgs(TimeSpan timeConsumed,double totalSeconds, double hourlyRate,double totalFees, enTimeStatus timeStatus)
            {
                TimeConsumed = timeConsumed;
                TotalSeconds = totalSeconds;
                HourlyRate = hourlyRate;
                TotalFees = totalFees;
                TimeStatus = timeStatus;
            }
        }

        public event EventHandler<ManageTableTimerEventArgs> SessionEnd;

        ManageTableTimerEventArgs GetnewManageTableTimerEventArgsWithDefultVlaues()
        {
            return new ManageTableTimerEventArgs(_TimeConsumed, TotalSeconds,_HourlyRate,TotalFees, _TimeStatus);
        }
        protected virtual void RaiseSessionEnd()
        {
            RaiseSessionEnd(GetnewManageTableTimerEventArgsWithDefultVlaues());
        }
        protected virtual void RaiseSessionEnd(ManageTableTimerEventArgs e)
        {
            SessionEnd?.Invoke(this, e);
        }
        public enum enTimeStatus { TimeRemaining = 1, TimeStoped = 2, TimeEnd = 3 }
        enTimeStatus _TimeStatus = enTimeStatus.TimeEnd;

        
        string _TableName = "Table 1";
        [Category("Pool Config")]
            
        public string TableName
        { 
            get { return _TableName; } 
            set
            {
                _TableName = value;
                gbTableManager.Text = _TableName;
            }
        }
        string _TablePalyer = "Player 1";
        [Category("Pool Config")]
        public string TablePalyer
        { 
            get { return _TablePalyer; } 
            set
            {
                _TablePalyer = value;
                lblPlayerName.Text = _TablePalyer;
            }
        }

        TimeSpan _TimeConsumed;
       
        public TimeSpan TimeConsumed { get { return _TimeConsumed; } }

        public double TotalSeconds { get { return _TimeConsumed.TotalSeconds; } }
        double _HourlyRate = 15;
        [Category("Pool Config")]
        public double HourlyRate
        {
            get { return _HourlyRate; }
            set { _HourlyRate = value; }
        }
        public double TotalFees { get { return _HourlyRate * TimeConsumed.TotalHours; } }

        public ManageTableTimer()
        {
            InitializeComponent();
        }

        public void Start()
        {
            timer1?.Start();
            _TimeStatus = enTimeStatus.TimeRemaining;
            btnStart_Stop.Text = "Stop";
            _TimeConsumed = TimeSpan.Zero;
            lblTime.Text = _TimeConsumed.ToString(@"hh\:mm\:ss");
        }

        void Pause()
        {
            _TimeStatus = enTimeStatus.TimeRemaining;
            btnStart_Stop.Text = "Stop";
            timer1?.Start();
        }

        public void Stop()
        {

            timer1?.Stop();
            _TimeStatus = enTimeStatus.TimeStoped;
            btnStart_Stop.Text = "Pause";

        }

        

        public void EndSession()
        {
            timer1?.Stop();
            _TimeStatus = enTimeStatus.TimeEnd;
            btnStart_Stop.Text = "Start";
            //the Session Is End;
            RaiseSessionEnd();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _TimeConsumed = _TimeConsumed.Add(TimeSpan.FromSeconds(1));
            lblTime.Text = _TimeConsumed.ToString(@"hh\:mm\:ss");


        }

        private void btnStart_Stop_Click(object sender, EventArgs e)
        {
            switch (_TimeStatus)
            {
                case enTimeStatus.TimeRemaining:
                    Stop();
                    break;
                case enTimeStatus.TimeStoped:
                    Pause();
                    break;
                case enTimeStatus.TimeEnd:
                    Start();
                    break;

            }

        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            if(_TimeStatus != enTimeStatus.TimeEnd) 
            EndSession();
        }
    }
}
