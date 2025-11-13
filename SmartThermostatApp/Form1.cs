

using System;
using System.Windows.Forms;

namespace SmartThermostatApp
{
    public partial class Form1 : Form
    {
        // Перечисление для всех состояний конечного автомата
        private enum ThermostatState
        {
            Off,
            Initial,
            Measuring,
            Adjusting,
            Heating,
            Cooling
        }

        // Переменные состояния
        private ThermostatState _currentState;
        private double _currentTemperature;
        private double _desiredTemperature;
        private Random _random = new Random();

        public Form1()
        {
            // Этот метод генерируется автоматически Visual Studio
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Начальная инициализация при загрузке формы
            _currentState = ThermostatState.Off;
            _currentTemperature = 20.0;
            _desiredTemperature = 22.0;

            // Настройка таймера, который будет управлять циклами FSM
            timerFsm.Interval = 1000; // Интервал в миллисекундах (2 секунды)

            UpdateUI();
            Log("Термостат выключен. Нажмите 'Включить' для запуска.");
        }

        // Главный цикл конечного автомата, вызываемый таймером
        private void timerFsm_Tick(object sender, EventArgs e)
        {
            switch (_currentState)
            {
                case ThermostatState.Initial:
                    Log("Состояние: Начальное -> Переход к измерению.");
                    _currentState = ThermostatState.Measuring;
                    break;

                case ThermostatState.Measuring:
                    Log("Состояние: Измерение температуры.");
                    // Имитация небольших естественных колебаний температуры
                    _currentTemperature += (_random.NextDouble() - 0.5) * 0.2; // ~ +-0.1°C
                    Log($" -> Текущая температура: {_currentTemperature:F1}°C");
                    _currentState = ThermostatState.Adjusting;
                    break;

                case ThermostatState.Adjusting:
                    Log("Состояние: Регулировка.");
                    if (Math.Abs(_currentTemperature - _desiredTemperature) < 0.5)
                    {
                        Log(" -> Температура в норме. Продолжаем наблюдение.");
                        _currentState = ThermostatState.Measuring;
                    }
                    else if (_currentTemperature < _desiredTemperature)
                    {
                        Log(" -> Температура ниже желаемой. Включаем отопление.");
                        _currentState = ThermostatState.Heating;
                    }
                    else // _currentTemperature > _desiredTemperature
                    {
                        Log(" -> Температура выше желаемой. Включаем охлаждение.");
                        _currentState = ThermostatState.Cooling;
                    }
                    break;

                case ThermostatState.Heating:
                    Log("Состояние: Отопление.");
                    _currentTemperature += 0.5; // Имитация работы отопителя
                    Log($" -> Температура повысилась до {_currentTemperature:F1}°C");
                    _currentState = ThermostatState.Measuring; // Возвращаемся к измерению
                    break;

                case ThermostatState.Cooling:
                    Log("Состояние: Охлаждение.");
                    _currentTemperature -= 0.5; // Имитация работы кондиционера
                    Log($" -> Температура понизилась до {_currentTemperature:F1}°C");
                    _currentState = ThermostatState.Measuring; // Возвращаемся к измерению
                    break;
            }
            UpdateUI();
        }

        // --- Обработчики событий кнопок ---

        private void btnIncrease_Click(object sender, EventArgs e)
        {
            _desiredTemperature += 0.5;
            Log($"ПОЛЬЗОВАТЕЛЬ: Желаемая t° установлена: {_desiredTemperature:F1}°C");

            // Мы больше не вызываем логику вручную.
            // Просто обновляем надписи на экране.
            // Работающий таймер сам увидит изменение при следующем тике.
            UpdateUI();
        }

        private void btnDecrease_Click(object sender, EventArgs e)
        {
            _desiredTemperature -= 0.5;
            Log($"ПОЛЬЗОВАТЕЛЬ: Желаемая t° установлена: {_desiredTemperature:F1}°C");

            // Аналогично, просто обновляем интерфейс.
            UpdateUI();
        }

        private void btnOnOff_Click(object sender, EventArgs e)
        {
            if (timerFsm.Enabled)
            {
                // Выключаем термостат
                timerFsm.Stop();
                _currentState = ThermostatState.Off;
                Log("Термостат выключен.");
            }
            else
            {
                // Включаем термостат
                _currentState = ThermostatState.Initial;
                timerFsm.Start();
                Log("Термостат включен.");
                timerFsm_Tick(this, EventArgs.Empty); // Сразу делаем первый шаг, не дожидаясь таймера
            }
            UpdateUI();
        }

        // --- Вспомогательные методы ---

        private void UpdateUI()
        {
            lblCurrentState.Text = $"Состояние: {GetStateInRussian(_currentState)}";
            lblCurrentTemp.Text = $"Текущая t°: {_currentTemperature:F1}°C";
            lblDesiredTemp.Text = $"Желаемая t°: {_desiredTemperature:F1}°C";
            btnOnOff.Text = timerFsm.Enabled ? "Выключить" : "Включить";
        }

        private void Log(string message)
        {
            string logEntry = $"[{DateTime.Now:HH:mm:ss}] {message}";
            listBoxLog.Items.Insert(0, logEntry);
        }

        // --- Вспомогательные методы ---

        private string GetStateInRussian(ThermostatState state)
        {
            switch (state)
            {
                case ThermostatState.Off:
                    return "Выключено";
                case ThermostatState.Initial:
                    return "Начальное";
                case ThermostatState.Measuring:
                    return "Измерение";
                case ThermostatState.Adjusting:
                    return "Регулировка";
                case ThermostatState.Heating:
                    return "Отопление";
                case ThermostatState.Cooling:
                    return "Охлаждение";
                default:
                    // Если мы когда-нибудь добавим новое состояние и забудем его перевести,
                    // в интерфейсе отобразится его английское название.
                    return state.ToString();
            }
        }
    }
}
