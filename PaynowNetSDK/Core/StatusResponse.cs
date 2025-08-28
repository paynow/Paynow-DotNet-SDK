using System;
using System.Collections.Generic;
using Webdev.Exceptions;

namespace Webdev.Core
{
    public class StatusResponse : CanFail, IResponse
    {
        /// <summary>
        /// InitResponse constructor.
        /// </summary>
        /// <param name="response">Response data sent from Paynow</param>
        /// <exception cref="InvalidIntegrationException">If the error returned from paynow is</exception>
        public StatusResponse(IDictionary<string, string> response)
        {
            Data = response;

            Load();
        }

        protected IDictionary<string, string> Data { get; }

        protected bool WasSuccessful { get; set; }

        public string Reference { get; set; }

        public decimal Amount { get; set; }

        public bool WasPaid { get; set; }


        /// <summary>
        /// Gets a boolean indicating whether a request succeeded or failed
        /// </summary>
        /// <returns></returns>
        public bool Success()
        {
            return WasSuccessful;
        }

        /// <summary>
        /// Reads through the response data sent from Paynow
        /// </summary>
        private void Load()
        {
            if (!Data.ContainsKey("error"))
                WasSuccessful = true;

            if (Data.TryGetValue("status", out var status)) WasPaid = status.ToLower() == Constants.ResponsePaid;

            if (Data.TryGetValue("amount", out var amount)) Amount = Convert.ToDecimal(amount);

            if (Data.TryGetValue("reference", out var reference)) Reference = reference;

            if (WasSuccessful) return;

            if (Data.TryGetValue("error", out var error)) Fail(error);
        }

        /// <summary>
        /// Returns the poll URL sent from Paynow
        /// </summary>
        /// <returns></returns>
        public string PollUrl()
        {
            return Data.TryGetValue("pollurl", out var pollUrl) ? pollUrl : "";
        }

        public bool Paid()
        {
            return WasPaid;
        }


        /// <summary>
        /// Get the original data sent from Paynow
        /// </summary>
        /// <returns></returns>
        public IDictionary<string, string> GetData()
        {
            return Data;
        }
    }
}