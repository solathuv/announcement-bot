namespace AnnouncementBot.Domain.Enums
{
    public enum DeliveryErrorStatus
    {
        // Коды совпадают с HTTP-статусами Telegram API, чтобы ошибку можно было сопоставить без маппинга
        None = 0,
        BadRequest = 400,
        Unauthorized = 401,
        Forbidden = 403,
        NotFound = 404,
        TooManyRequests = 429,
        InternalServerError = 500,
        // -1 отделяет сетевой сбой от ответа сервера, такой сбой считается временным
        NetworkError = -1
    }
}
