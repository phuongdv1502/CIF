using System;
using System.Collections.Generic;
using System.Text;

namespace CIFService.Repositories.Contract
{
    public interface IDatabaseTransaction : IDisposable
    {
        void Commit();

        void Rollback();
    }
}
