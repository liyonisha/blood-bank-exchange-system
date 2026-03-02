namespace BloodBank.Application.Helpers;

/// <summary>
/// Pure HTML email / SMS text templates used across Application command handlers.
/// Keeping templates here avoids a dependency from Application → Infrastructure.
/// </summary>
public static class NotificationTemplates
{
    // ── Shared wrapper ─────────────────────────────────────────────────────────
    private static string Wrap(string title, string content) => $"""
        <!DOCTYPE html>
        <html lang="en">
        <head><meta charset="UTF-8"/><title>{title}</title></head>
        <body style="margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif;">
          <table width="100%" cellpadding="0" cellspacing="0" style="background:#f4f4f4;padding:30px 0;">
            <tr><td align="center">
              <table width="600" cellpadding="0" cellspacing="0"
                     style="background:#fff;border-radius:8px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.08);">
                <tr>
                  <td style="background:#c0392b;padding:24px 32px;">
                    <span style="font-size:22px;font-weight:bold;color:#fff;">&#x1F489; BloodBank</span>
                    &nbsp;&nbsp;
                    <span style="font-size:12px;color:#f5a5a0;">Healthcare Blood Bank System</span>
                  </td>
                </tr>
                <tr><td style="padding:32px;">{content}</td></tr>
                <tr>
                  <td style="background:#f9f9f9;padding:20px 32px;border-top:1px solid #eee;">
                    <p style="margin:0;font-size:12px;color:#999;text-align:center;">
                      Automated message — please do not reply.
                    </p>
                  </td>
                </tr>
              </table>
            </td></tr>
          </table>
        </body>
        </html>
        """;

    // ── Welcome ────────────────────────────────────────────────────────────────
    public static string WelcomeEmail(string name, string role) =>
        Wrap("Welcome to BloodBank", $"""
            <h2 style="color:#c0392b;margin-top:0;">Welcome to BloodBank! 🩸</h2>
            <p style="color:#555;font-size:15px;">Dear <strong>{name}</strong>,</p>
            <p style="color:#555;font-size:15px;">
              Your account has been successfully created as a <strong>{role}</strong>.
              You can now log in and start using the system.
            </p>
            <p style="color:#c0392b;font-size:14px;font-weight:bold;">
              Every donation saves up to 3 lives. Thank you for being part of this mission. 💪
            </p>
            """);

    // ── Appointment confirmation ───────────────────────────────────────────────
    public static string AppointmentConfirmation(
        string donorName, string hospitalName, string dateTime, string? notes = null) =>
        Wrap("Appointment Confirmed", $"""
            <h2 style="color:#16a34a;margin-top:0;">✅ Appointment Confirmed</h2>
            <p style="color:#555;font-size:15px;">Dear <strong>{donorName}</strong>,</p>
            <p style="color:#555;font-size:15px;">
              Your blood donation appointment has been scheduled.
            </p>
            <table width="100%" cellpadding="0" cellspacing="0"
                   style="background:#f0fdf4;border:1px solid #bbf7d0;border-radius:8px;margin:20px 0;">
              <tr><td style="padding:20px;">
                <table width="100%" cellpadding="6">
                  <tr>
                    <td style="color:#888;font-size:13px;width:40%;">Hospital</td>
                    <td style="font-weight:bold;color:#333;">{hospitalName}</td>
                  </tr>
                  <tr>
                    <td style="color:#888;font-size:13px;">Date &amp; Time</td>
                    <td style="font-weight:bold;color:#333;">{dateTime}</td>
                  </tr>
                  {(notes != null ? $"<tr><td style=\"color:#888;font-size:13px;\">Notes</td><td style=\"color:#555;\">{notes}</td></tr>" : "")}
                </table>
              </td></tr>
            </table>
            <p style="color:#555;font-size:14px;">
              <strong>Before your appointment:</strong> stay hydrated, eat a meal, and bring valid ID. 💚
            </p>
            """);

    // ── Appointment reminder ───────────────────────────────────────────────────
    public static string AppointmentReminder(
        string donorName, string hospitalName, string dateTime) =>
        Wrap("Appointment Reminder", $"""
            <h2 style="color:#d97706;margin-top:0;">⏰ Appointment Reminder</h2>
            <p style="color:#555;font-size:15px;">Dear <strong>{donorName}</strong>,</p>
            <p style="color:#555;font-size:15px;">
              Reminder: you have a donation appointment <strong>tomorrow</strong>.
            </p>
            <table width="100%" cellpadding="0" cellspacing="0"
                   style="background:#fffbeb;border:1px solid #fde68a;border-radius:8px;margin:20px 0;">
              <tr><td style="padding:20px;">
                <table width="100%" cellpadding="6">
                  <tr>
                    <td style="color:#888;font-size:13px;width:40%;">Hospital</td>
                    <td style="font-weight:bold;color:#333;">{hospitalName}</td>
                  </tr>
                  <tr>
                    <td style="color:#888;font-size:13px;">Date &amp; Time</td>
                    <td style="font-weight:bold;color:#333;">{dateTime}</td>
                  </tr>
                </table>
              </td></tr>
            </table>
            """);

    // ── Urgent blood request alert (sent to donors) ────────────────────────────
    public static string BloodRequestAlert(
        string donorName, string bloodType, string hospitalName,
        string componentType, string priority, string city) =>
        Wrap("Urgent Blood Request", $"""
            <h2 style="color:#c0392b;margin-top:0;">🚨 Urgent Blood Request</h2>
            <p style="color:#555;font-size:15px;">Dear <strong>{donorName}</strong>,</p>
            <p style="color:#555;font-size:15px;">A hospital near you urgently needs your blood type.</p>
            <table width="100%" cellpadding="0" cellspacing="0"
                   style="background:#fff5f5;border:1px solid #fecaca;border-radius:8px;margin:20px 0;">
              <tr><td style="padding:20px;">
                <table width="100%" cellpadding="6">
                  <tr>
                    <td style="color:#888;font-size:13px;width:40%;">Blood Type</td>
                    <td style="font-weight:bold;color:#c0392b;font-size:18px;">{bloodType}</td>
                  </tr>
                  <tr>
                    <td style="color:#888;font-size:13px;">Component</td>
                    <td style="font-weight:bold;color:#333;">{componentType}</td>
                  </tr>
                  <tr>
                    <td style="color:#888;font-size:13px;">Hospital</td>
                    <td style="font-weight:bold;color:#333;">{hospitalName}</td>
                  </tr>
                  <tr>
                    <td style="color:#888;font-size:13px;">City</td>
                    <td style="font-weight:bold;color:#333;">{city}</td>
                  </tr>
                  <tr>
                    <td style="color:#888;font-size:13px;">Priority</td>
                    <td style="font-weight:bold;color:{(priority == "Critical" ? "#dc2626" : "#ca8a04")};">{priority}</td>
                  </tr>
                </table>
              </td></tr>
            </table>
            <p style="color:#555;font-size:14px;">Log in to respond. Every donation saves lives. 🩸</p>
            """);

    // ── Low inventory alert (for hospital admin) ───────────────────────────────
    public static string LowInventoryAlert(
        string adminName, string hospitalName, string bloodType,
        string componentType, int currentUnits, int threshold) =>
        Wrap("Low Blood Inventory Alert", $"""
            <h2 style="color:#c0392b;margin-top:0;">⚠️ Low Blood Inventory Alert</h2>
            <p style="color:#555;font-size:15px;">Dear <strong>{adminName}</strong>,</p>
            <p style="color:#555;font-size:15px;">
              Inventory at <strong>{hospitalName}</strong> is critically low.
            </p>
            <table width="100%" cellpadding="0" cellspacing="0"
                   style="background:#fff5f5;border:1px solid #fecaca;border-radius:8px;margin:20px 0;">
              <tr><td style="padding:20px;">
                <table width="100%" cellpadding="6">
                  <tr>
                    <td style="color:#888;font-size:13px;width:40%;">Blood Type</td>
                    <td style="font-weight:bold;color:#c0392b;font-size:18px;">{bloodType}</td>
                  </tr>
                  <tr>
                    <td style="color:#888;font-size:13px;">Component</td>
                    <td style="font-weight:bold;color:#333;">{componentType}</td>
                  </tr>
                  <tr>
                    <td style="color:#888;font-size:13px;">Current Stock</td>
                    <td style="font-weight:bold;color:#c0392b;">{currentUnits} units</td>
                  </tr>
                  <tr>
                    <td style="color:#888;font-size:13px;">Minimum Threshold</td>
                    <td style="font-weight:bold;color:#333;">{threshold} units</td>
                  </tr>
                </table>
              </td></tr>
            </table>
            <p style="color:#555;font-size:14px;">Please create a blood request or initiate a transfer immediately.</p>
            """);

    // ── SMS text messages ──────────────────────────────────────────────────────
    public static string SmsWelcome(string name, string role) =>
        $"Welcome to BloodBank, {name}! Your {role} account is ready. Thank you for joining us and helping save lives. 🩸";

    public static string SmsAppointmentReminder(string donorName, string hospitalName, string dateTime) =>
        $"BloodBank Reminder: Hi {donorName}, your blood donation appointment at {hospitalName} is tomorrow at {dateTime}. Thank you!";

    public static string SmsBloodRequestAlert(string donorName, string bloodType, string hospitalName) =>
        $"BloodBank URGENT: Hi {donorName}, {hospitalName} urgently needs {bloodType} blood. Please log in to respond. Thank you!";
}
