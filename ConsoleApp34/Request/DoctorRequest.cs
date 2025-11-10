using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital;
using Hospital.Entities;

namespace Hospital.Request
{
    public class DoctorRequest
    {
        public async Task AddAsync(Doctor doctor)
        {
            if (doctor == null)
            {
                throw new ArgumentNullException(nameof(doctor));
            }

            if (doctor != null)
            {
                throw new Exception($"Доктора под номером {doctor.Id} уже существует");
            }

        }

        public async Task RemoveAsync(Doctor doctor)
        {
            if (doctor == null)
            {
                throw new ArgumentNullException(nameof(doctor));
            }

            if (doctor == null)
            {
                throw new Exception($"Доктора под номером {doctor.Id} не существует");
            }
        }

        public async Task UpdateAsync(Doctor doctor)
        {
        }
    }
}

