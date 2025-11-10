using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital;
using Hospital.Entities;

namespace Hospital.Request
{
    public class PatientRequest
    {
        public async Task AddAsync(Patient patient)
        {
            if (patient == null)
            {
                throw new ArgumentNullException(nameof(patient));
            }

            if (patient != null)
            {
                throw new Exception($"Пациента под номером {patient.Id} уже существует");
            }

        }

        public async Task RemoveAsync(Patient patient)
        {
            if (patient == null)
            {
                throw new ArgumentNullException(nameof(patient));
            }

            if (patient == null)
            {
                throw new Exception($"Пациента под номером {patient.Id} не существует");
            }
        }

        public async Task UpdateAsync(Patient patient)
        {
        }
    }
}

