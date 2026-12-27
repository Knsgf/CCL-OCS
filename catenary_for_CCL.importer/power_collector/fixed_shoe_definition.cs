using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Proxies;
using System.Text;
using System.Threading.Tasks;

using catenary_for_CCL.types;

using LocoSim.Implementations;

using UnityEngine;

namespace catenary_for_CCL.importer.power_collector;

[editor_proxy(typeof(fixed_shoe_definition_proxy))]
internal class fixed_shoe_definition: power_collector_common_ports_definition, electric_component_defition
{
    public void map_from(MonoBehaviour proxy)
    {
        ID = ((fixed_shoe_definition_proxy) proxy).ID;
    }

    public override SimComponent InstantiateImplementation() => new fixed_shoe(this);
}
