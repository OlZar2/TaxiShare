namespace TS.Domain.RequestDomain.Exceptions;

public class IncompleteRouteDataException() : 
    Exception("request must contain either coordinates or placesId") { }