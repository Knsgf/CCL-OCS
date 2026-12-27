using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace catenary_for_CCL.importer.power_collector;

internal class fixed_shoe: power_collector_common_ports
{
    public fixed_shoe(fixed_shoe_definition definition): base(definition)
    {}
    
    public override void Tick(float _)
    {
        _voltage_readout.Value = (_in_contact.Value >= 0.5f) ? _wire_voltage.Value : 0.0f;
    }
}
