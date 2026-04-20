using System;
using QuickFix;
using QuickFix.Fields;
using QuickFix.FIX44;
using Message = QuickFix.Message;

namespace SimpleAcceptor;

/// <summary>
/// Just a simple server that will let you connect to it and ignore any
/// application-level messages you send to it.
/// Note that this app is *NOT* a message cracker.
/// </summary>

public class SimpleAcceptorApp : QuickFix.MessageCracker, QuickFix.IApplication
{
    public void FromApp(Message message, SessionID sessionID)
    {
        Console.WriteLine("IN:  " + message);
        Crack(message, sessionID);
    }

    public void ToApp(Message message, SessionID sessionID)
    {
        Console.WriteLine("OUT: " + message);
    }

    public void FromAdmin(Message message, SessionID sessionID)
    {
        Console.WriteLine("IN:  " + message);
    }

    public void ToAdmin(Message message, SessionID sessionID)
    {
        Console.WriteLine("OUT:  " + message);
    }

    public void OnCreate(SessionID sessionID) { }
    public void OnLogout(SessionID sessionID) { }
    public void OnLogon(SessionID sessionID) { }
    
    public void OnMessage(NewOrderSingle order, SessionID sessionID)
    {
        // Extract order fields
        var clOrdId = order.ClOrdID.Value;
        var symbol = order.Symbol.Value;
        var side = order.Side.Value;
        var qty = order.OrderQty.Value;

        // Send back a fill (ExecutionReport)
        var report = new ExecutionReport(
            new OrderID(Guid.NewGuid().ToString()),
            new ExecID(Guid.NewGuid().ToString()),
            new ExecType(ExecType.FILL),
            new OrdStatus(OrdStatus.FILLED),
            new Symbol(symbol),
            new Side(side),
            new LeavesQty(0),
            new CumQty(qty),
            new AvgPx(150.00m)
        );

        report.Set(new ClOrdID(clOrdId));
        report.Set(new LastQty(qty));
        report.Set(new LastPx(150.00m));

        Session.SendToTarget(report, sessionID);
    }
    
    
}
