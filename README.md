# SignalRWorkshop (start) — инструкция для воркшопа

Это стартовая ветка для воркшопа. Здесь лежит готовый UI (красивые кнопки, прогресс-бары, чат) и небольшие helper-функции для обновления интерфейса. На воркшопе мы не будем тратить время на верстку — участники допишут только логику real-time (SignalR) в клиенте.

---

## Что в ветке `start`
- `Program.cs` — минимальный: отдаёт статические файлы (`UseDefaultFiles`, `UseStaticFiles`) — сервер уже отдаёт UI, но SignalR ещё не подключён.  
- `wwwroot/index.html` — полный UI (кнопки голосования, прогресс-бары, чат) и helper-функции: `setCounts(obj)` и `appendMsg(text)`; место для вставки SignalR-кода помечено `// TODO: add signalr`.  
- `.gitignore`, прочие вспомогательные файлы.

---

## Требования 
- .NET SDK 6/7/8  
- Браузер (Chrome/Firefox)  
- Локальная сеть (Wi-Fi) для подключения устройств или ngrok для публичного доступа

---

## Быстрый запуск (ведущий / участники)
1. Клонировать и перейти в ветку:

git clone https://github.com/MariyaKulidzhanova/SignalRWorkshop.git
git checkout start

2. dotnet restore
dotnet run --urls "http://0.0.0.0:5000"

