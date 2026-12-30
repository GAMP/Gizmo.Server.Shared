namespace Gizmo.Server.Extensibility
{
    /// <summary>
    /// Represents a user's calculated balance state.
    /// </summary>
    /// <remarks>
    /// This is a mutable data object that flows through the balance calculation pipeline.
    /// The host creates instances during balance calculation, and
    /// <see cref="IUserBalanceHandler.HandlePostBalanceAsync"/> implementations may modify
    /// property values to adjust the final balances.
    /// <para>
    /// Computed properties (<see cref="Balance"/>, <see cref="TimeProductBalance"/>,
    /// <see cref="UsageBalance"/>, <see cref="TotalOutstanding"/>) are derived from the
    /// mutable properties and reflect changes automatically.
    /// </para>
    /// </remarks>
    public sealed class UserBalanceData
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the total user deposits.
        /// </summary>
        public decimal Deposits { get; set; }

        /// <summary>
        /// Gets or sets the total user points.
        /// </summary>
        public int Points { get; set; }

        /// <summary>
        /// Gets or sets the outstanding amount on invoices.
        /// </summary>
        public decimal OnInvoices { get; set; }

        /// <summary>
        /// Gets or sets the outstanding amount on invoiced usage sessions.
        /// </summary>
        public decimal OnInvoicedUsage { get; set; }

        /// <summary>
        /// Gets or sets the outstanding amount on current active usage.
        /// </summary>
        public decimal OnActiveUsage { get; set; }

        /// <summary>
        /// Gets or sets the total time from time product purchases (in seconds).
        /// </summary>
        public double TimeProduct { get; set; }

        /// <summary>
        /// Gets or sets the total time from fixed time purchases (in seconds).
        /// </summary>
        public double TimeFixed { get; set; }

        /// <summary>
        /// Gets or sets the total available time based on deposits (in seconds).
        /// A <see langword="null"/> value indicates unlimited time.
        /// </summary>
        public double? AvailableTime { get; set; }

        /// <summary>
        /// Gets or sets the total available time including credit limit (in seconds).
        /// A <see langword="null"/> value indicates unlimited time.
        /// </summary>
        public double? AvailableCreditedTime { get; set; }

        /// <summary>
        /// Gets or sets the moment, in UTC, at which the running session of the user will be ended for a reservation
        /// on its host. A <see langword="null"/> value indicates that no reservation limits the time.
        /// </summary>
        /// <remarks>
        /// <see cref="AvailableTime"/> and <see cref="AvailableCreditedTime"/> already stop at this moment.
        /// </remarks>
        public DateTime? ReservationCutoffTime { get; set; }

        /// <summary>
        /// Gets or sets the id of the reservation behind <see cref="ReservationCutoffTime"/>.
        /// A <see langword="null"/> value indicates that no reservation limits the time.
        /// </summary>
        public int? ReservationCutoffId { get; set; }

        /// <summary>
        /// Gets or sets the time, in seconds, <see cref="AvailableTime"/> would be without the reservation.
        /// Meaningful only together with <see cref="ReservationCutoffTime"/>; a <see langword="null"/> value then
        /// indicates unlimited time.
        /// </summary>
        public double? TimeWithoutReservation { get; set; }

        /// <summary>
        /// Gets or sets the moment, in UTC, at which a reservation on the user's host ends the session, when that
        /// reservation is what limits <see cref="AvailableCreditedTime"/>.
        /// A <see langword="null"/> value indicates that no reservation limits the credited time.
        /// </summary>
        /// <remarks>
        /// A reservation can limit the credited time while the balance is what ends the plain time,
        /// so this is not always set together with <see cref="ReservationCutoffTime"/>.
        /// </remarks>
        public DateTime? CreditedReservationCutoffTime { get; set; }

        /// <summary>
        /// Gets or sets the time, in seconds, <see cref="AvailableCreditedTime"/> would be without the reservation.
        /// Meaningful only together with <see cref="CreditedReservationCutoffTime"/>; a <see langword="null"/> value
        /// then indicates unlimited time.
        /// </summary>
        public double? CreditedTimeWithoutReservation { get; set; }

        /// <summary>
        /// Gets or sets the moment, in UTC, since which a reservation the user is not part of holds the user's host
        /// while the session is left running.
        /// A <see langword="null"/> value indicates that there is no such reservation.
        /// </summary>
        /// <remarks>
        /// Set only where sessions are kept running when a reservation starts: nothing is cut and nobody is logged
        /// out there, so neither <see cref="ReservationCutoffTime"/> nor <see cref="CreditedReservationCutoffTime"/> is set.
        /// This is when the reservation began to hold the host, which can be before the user sat down:
        /// it reads as "holds this host since", not as "in conflict since".
        /// </remarks>
        public DateTime? ReservationConflictTime { get; set; }

        /// <summary>
        /// Gets or sets the id of the reservation behind <see cref="ReservationConflictTime"/>.
        /// </summary>
        public int? ReservationConflictId { get; set; }

        /// <summary>
        /// Gets the available balance (deposits minus all outstanding amounts).
        /// </summary>
        public decimal Balance => Deposits - OnInvoicedUsage - OnActiveUsage - OnInvoices;

        /// <summary>
        /// Gets the total time product balance (time product + fixed time).
        /// </summary>
        public double TimeProductBalance => TimeProduct + TimeFixed;

        /// <summary>
        /// Gets the total usage balance (invoiced + active usage).
        /// </summary>
        public decimal UsageBalance => OnInvoicedUsage + OnActiveUsage;

        /// <summary>
        /// Gets the total outstanding amount (invoices + active usage).
        /// </summary>
        public decimal TotalOutstanding => OnInvoices + OnActiveUsage;
    }
}
