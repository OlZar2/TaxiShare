namespace TS.Domain.Shared.Errors;

public static class IssueCodes
{
    public const string Required        = "REQUIRED";
    public const string InvalidFormat   = "INVALID_FORMAT";
    public const string TooShort        = "TOO_SHORT";
    public const string TooLong         = "TOO_LONG";
    public const string TooLarge        = "TOO_LARGE";
    public const string TooSmall        = "TOO_SMALL";
    public const string NotUnique       = "NOT_UNIQUE";
    public const string InvalidValue    = "INVALID_VALUE";
    public const string InvalidDate     = "INVALID_DATE";
    public const string PasswordWeak    = "PASSWORD_WEAK";
    public const string AccessDenied    = "ACCESS_DENIED";
    public const string ValidationFailed= "VALIDATION_FAILED";
    public const string InternalError   = "INTERNAL_ERROR";
    public const string Unauthorized    = "UNAUTHORIZED";
    public const string NotFound        = "NOT_FOUND";
    public const string InvalidCredentials    = "INVALID_CREDENTIALS";
    public const string Conflict    = "CONFLICT";
    
    public static class Request
    {
        public const string SameStartEndPlace = "SAME_START_END_PLACE";
        public const string DriverAccountEmpty = "DRIVER_ACCOUNT_EMPTY";
        public const string TooYearly = "TOO_YEARLY";
        public const string TooLate = "TOO_LATE";
        public const string NotEnoughSeats = "NOT_ENOUGH_SEATS";
        public const string AlreadyJoined = "ALREADY_JOINED";
        public const string TooLateToLeave = "TOO_LATE_TO_LEAVE";
        public const string WrongOccupiedSeatsCount = "WRONG_OCCUPIED_SEATS_COUNT";
        public const string OccupiedSeat = "OCCUPIED_SEAT";
        public const string WrongRequestType = "WRONG_REQUEST_TYPE";
        public const string CandidateAlreadyChosen = "CANDIDATE_ALREADY_CHOSEN";
        public const string JoinedInOtherRole = "JOINED_IN_OTHER_ROLE";
    }

    public static class User
    {
        public const string TooManyRequests = "TOO_MANY_REQUESTS";
        public const string UserBlocked = "USER_BLOCKED";
    }

    public static class Application
    {
        public const string ConcurrentRequest = "CONCURRENT_REQUEST";
    }
    
    public static class File
    {
        public const string Empty = "EMPTY_FILE";
        public const string Corrupted = "CORRUPTED_FILE";
        public const string ForbiddenFormat = "FORBIDDEN_FORMAT";
    }
    
    public static class Telegram
    {
        public const string LoginCheckFailed = "LOGIN_CHECK_FAILED";
    }
    
    public static class Image
    {
        public const string UnknownFormat = "UNKNOWN_FORMAT";
    }
}