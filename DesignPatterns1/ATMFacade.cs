using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns1
{
    internal class ATMFacade
    {
        private Account account = new Account();
        private Bank bank = new Bank();
        private ATM atm = new ATM();

        public void WithdrawMoney()
        {
            account.VerifyAccount();
            bank.CheckBalance();
            atm.DispenseCash();
        }
    }
}
