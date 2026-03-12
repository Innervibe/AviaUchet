namespace AviaUchet.Services
{
    /// <summary>
    /// Статический класс для уведомления страниц об изменении данных.
    /// </summary>
    public static class DataUpdater
    {
        /// <summary>
        /// Событие, вызываемое при изменении данных в базе.
        /// </summary>
        public static event Action? OnDataUpdated;

        /// <summary>
        /// Вызывает уведомление об обновлении данных.
        /// </summary>
        public static void NotifyDataUpdated()
        {
            OnDataUpdated?.Invoke();
        }
    }
}