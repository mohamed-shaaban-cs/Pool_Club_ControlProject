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
        public enum enTimeStatus { TimeRemaining = 1, TimeStoped = 2, TimeEnd = 3 }
        enTimeStatus _TimeStatus;
        TimeSpan _TimeConsumed;
        public TimeSpan TimeConsumed { get { return _TimeConsumed; } }

        public double TotalScounds { get { return _TimeConsumed.TotalSeconds; } }
        double _HourlyRate;
        public double HourlyRate
        {
            get { return _HourlyRate; }
            set { _HourlyRate = value; }
        }
        public double TotalFees { get { return _HourlyRate * TimeConsumed.TotalHours; } }


        public class ManageTableTimerEventArgs : EventArgs
        {
            public enTimeStatus TimeStatus;
            public TimeSpan TimeConsumed;
            public double TotalScounds;
            public double HourlyRate;
            public double TotalFees;
            public ManageTableTimerEventArgs(TimeSpan timeConsumed, double hourlyRate, enTimeStatus timeStatus)
            {
                TimeConsumed = timeConsumed;
                TotalScounds = TimeConsumed.TotalSeconds;
                HourlyRate = hourlyRate;
                TotalFees = HourlyRate * TimeConsumed.TotalHours;
                TimeStatus = timeStatus;
            }
        }

        public event EventHandler<ManageTableTimerEventArgs> SessionEnd;

        ManageTableTimerEventArgs GetnewManageTableTimerEventArgsWithDefultVlaues()
        {
            return new ManageTableTimerEventArgs(_TimeConsumed, _HourlyRate, _TimeStatus)
        }
        protected virtual void RaiseSessionEnd()
        {
            RaiseSessionEnd(GetnewManageTableTimerEventArgsWithDefultVlaues());
        }
        protected virtual void RaiseSessionEnd(ManageTableTimerEventArgs e)
        {
            SessionEnd?.Invoke(this, e);
        }
        public ManageTableTimer()
        {
            InitializeComponent();
        }

        public void Start()
        {
            if (_TimeStatus != enTimeStatus.TimeRemaining)
                return;

            timer1?.Start();
            _TimeStatus = enTimeStatus.TimeRemaining;
            btnStart_Stop.Text = "Stop";
            _TimeConsumed = TimeSpan.Zero;
            lblTime.Text = _TimeConsumed.ToString(@"hh\:mm\:ss");
        }

        void Pause()
        {
            if (_TimeStatus != enTimeStatus.TimeRemaining)
                return;

            _TimeStatus = enTimeStatus.TimeRemaining;
            btnStart_Stop.Text = "Stop";
            timer1?.Start();
        }

        public void Stop()
        {
            if (_TimeStatus != enTimeStatus.TimeStoped)
                return;

            timer1?.Stop();
            _TimeStatus = enTimeStatus.TimeStoped;
            btnStart_Stop.Text = "Pause";

        }

        

        public void EndSession()
        {
            if (_TimeStatus != enTimeStatus.TimeEnd)
                return;

            timer1?.Stop();
            _TimeStatus = enTimeStatus.TimeEnd;
            btnStart_Stop.Text = "Start";
            //the Session Is End;
            RaiseSessionEnd();
        }

        private void label2_Click(object sender, EventArgs e)
        {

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
