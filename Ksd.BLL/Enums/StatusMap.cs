using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.Enums;

public static class StatusMap
{
    public static OrderStatus ToStatus(string code) => code switch
    {
        "new" => OrderStatus.New,
        "awaiting_payment" => OrderStatus.AwaitingPayment,
        "paid" => OrderStatus.Paid,
        "assigned" => OrderStatus.Assigned,
        "in_transit" => OrderStatus.InTransit,
        "delivered" => OrderStatus.Delivered,
        "not_delivered" => OrderStatus.NotDelivered,
        "cancelled" => OrderStatus.Cancelled,
        _ => throw new ArgumentException("Неизвестный статус: " + code)
    };

    public static string ToCode(OrderStatus status) => status switch
    {
        OrderStatus.New => "new",
        OrderStatus.AwaitingPayment => "awaiting_payment",
        OrderStatus.Paid => "paid",
        OrderStatus.Assigned => "assigned",
        OrderStatus.InTransit => "in_transit",
        OrderStatus.Delivered => "delivered",
        OrderStatus.NotDelivered => "not_delivered",
        OrderStatus.Cancelled => "cancelled",
        _ => throw new ArgumentException(status.ToString())
    };

    public static UserRole ToRole(string code) => code switch
    {
        "Client" => UserRole.Client,
        "courier" => UserRole.Courier,
        "operator" => UserRole.Operator,
        "Admin" => UserRole.Admin,
        _ => throw new ArgumentException("Неизвестная роль: " + code)
    };

    public static string ToRoleCode(UserRole role) => role switch
    {
        UserRole.Client => "Client",
        UserRole.Courier => "courier",
        UserRole.Operator => "operator",
        UserRole.Admin => "Admin",
        _ => throw new ArgumentException(role.ToString())
    };
}