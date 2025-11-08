using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public static class TcpProtocol
{
    // Login
    public static string LOGIN_REQUEST = "LOGIN";
    public static string LOGIN_SUCCESS = "LOGIN_OK";
    public static string LOGIN_FAILED = "LOGIN_FAIL";

    // Register
    public static string REGISTER_REQUEST = "REGISTER";
    public static string REGISTER_SUCCESS = "REGISTER_OK";
    public static string REGISTER_FAILED = "REGISTER_FAIL";
    public static string EMAIL_EXISTS = "EMAIL_EXISTS";
    public static string PHONE_EXISTS = "PHONE_EXISTS";

    // Profile
    public static string GET_PROFILE = "GET_PROFILE";
    public static string PROFILE_SUCCESS = "PROFILE_OK";
    public static string PROFILE_FAILED = "PROFILE_FAIL";

    public static string PROFILE_UPDATE = "PROFILE_UPDATE";
    public static string PROFILE_UPDATE_SUCCESS = "PROFILE_UPDATE_OK";
    public static string PROFILE_UPDATE_FAILED = "PROFILE_UPDATE_FAIL";

    // --- USER MANAGEMENT ---
    // List users
    public const string GET_USER_LIST_REQUEST = "GET_USER_LIST";
    public const string GET_USER_LIST_SUCCESS = "GET_USER_LIST_OK";
    public const string GET_USER_LIST_FAILED = "GET_USER_LIST_FAIL";

    // detail user
    public const string GET_USER_INFO_REQUEST = "GET_USER_INFO";
    public const string GET_USER_INFO_SUCCESS = "GET_USER_INFO_OK";
    public const string GET_USER_INFO_FAILED = "GET_USER_INFO_FAIL";

    // update user
    public const string UPDATE_USER_REQUEST = "UPDATE_USER";
    public const string UPDATE_USER_SUCCESS = "UPDATE_USER_OK";
    public const string UPDATE_USER_FAILED = "UPDATE_USER_FAIL";

    // change pass
    public const string CHANGE_PASSWORD_REQUEST = "CHANGE_PASSWORD";
    public const string CHANGE_PASSWORD_SUCCESS = "CHANGE_PASSWORD_OK";
    public const string CHANGE_PASSWORD_FAILED = "CHANGE_PASSWORD_FAIL";

    // delete pass
    public const string DELETE_USER_REQUEST = "DELETE_USER";
    public const string DELETE_USER_SUCCESS = "DELETE_USER_OK";
    public const string DELETE_USER_FAILED = "DELETE_USER_FAIL";

    // lock user
    public const string LOCK_USER_REQUEST = "LOCK_USER";
    public const string LOCK_USER_SUCCESS = "LOCK_USER_OK";
    public const string LOCK_USER_FAILED = "LOCK_USER_FAIL";

    public const string UNLOCK_USER_REQUEST = "UNLOCK_USER";
    public const string UNLOCK_USER_SUCCESS = "UNLOCK_USER_OK";
    public const string UNLOCK_USER_FAILED = "UNLOCK_USER_FAIL";


    // --- SESSION / CONNECTION ---
    public const string LOGOUT_REQUEST = "LOGOUT";
    public const string LOGOUT_SUCCESS = "LOGOUT_OK";
    public const string LOGOUT_FAILED = "LOGOUT_FAIL";

    public const string PING = "PING";
    public const string PONG = "PONG";
}
