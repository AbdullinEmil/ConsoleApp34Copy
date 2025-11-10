using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital;
using Hospital.Entities;

namespace Hospital.Request
{
    public class AppointmentRequest
    {
        public async Task AddAsync(Appointment appointment)
        {
            if (appointment == null)
            {
                throw new ArgumentNullException(nameof(appointment));
            }

            if (appointment != null)
            {
                throw new Exception($"Диагноза под номером {appointment.Id} уже существует");
            }

        }

        public async Task RemoveAsync(Appointment appointment)
        {
            if (appointment == null)
            {
                throw new ArgumentNullException(nameof(appointment));
            }

            if (appointment == null)
            {
                throw new Exception($"Диагноза под номером {appointment.Id} не существует");
            }
        }

        public async Task UpdateAsync(Appointment appointment)
        {

        }
    }
}

