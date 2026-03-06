using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace WpfApp1.Classes
{
    public class Timer
    {
        public string Name { get; set; }
        public int IntervalSeconds { get; }
        private readonly Action<string> action;
        private Thread? thread;
        private CancellationTokenSource? cts; //Controls the cancellation of the timer thread

        public Timer(string name, int intervalSeconds, Action<string> action)
        {
            this.Name = name;
            this.IntervalSeconds = intervalSeconds;
            this.action = action;
        }

        public void Start()
        {
            cts = new CancellationTokenSource();
            thread = new Thread(() => Run(cts.Token));
            thread.IsBackground = true;
            thread.Start();
        }

        public void Stop()
        {
            cts?.Cancel(); //Sends a signal to the timer thread to stop
            cts?.Dispose(); //Cleans up the resources
            cts = null;
        }

        private void Run(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    Task.Delay(IntervalSeconds * 1000, cancellationToken).Wait(); // Stops immediately when cancellation is requested
                }
                catch (AggregateException ae) when (ae.InnerException is OperationCanceledException)
                {
                    break;
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                
                if (!cancellationToken.IsCancellationRequested)
                {
                    action?.Invoke(Name);
                }
            }
        }
    }
}
