using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Async_Task_Plugin
{
    public class Async_Task : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            // Obtain the Itracing service
            ITracingService tracingService =
            (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            // Obtain the execution context from the service provider.  
            IPluginExecutionContext context = (IPluginExecutionContext)
                serviceProvider.GetService(typeof(IPluginExecutionContext));

            // The InputParameters collection contains all the data passed in the message request.  
            if (context.InputParameters.Contains("Target") &&
                context.InputParameters["Target"] is Entity)
            {
                // Obtain the target entity from the input parameters.  
                Entity entity = (Entity)context.InputParameters["Target"];

                // Obtain the IOrganizationService instance which you will need for  
                // web service calls.  
                IOrganizationServiceFactory serviceFactory =
                    (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
                IOrganizationService service = serviceFactory.CreateOrganizationService(context.UserId);

             
                Guid lead = Guid.Empty;
               // decimal TotalProdValue = 0;
                try

                {
                    var msg = context.MessageName;
                    decimal TotalProdValue = (decimal)context.SharedVariables["TotalProdValue"];

                    if (msg == "Create")

                    {
                        if (context.SharedVariables.Contains("TotalProdValue"))
                        {
                           
                            tracingService.Trace("Async_Task: TotalProdValue: {0}", TotalProdValue.ToString());
                        }   

                        lead = entity.GetAttributeValue<EntityReference>("custom_lead")?.Id ?? Guid.Empty;

                        Entity Task = new Entity("task");
                        Task["subject"] = $"A new lead product has been created to this lead and Total Product value has been updated to {TotalProdValue}, Action need to be taken";
                        Task["regardingobjectid"] = new EntityReference("custom_lead", lead);

                        service.Create(Task);





                    }

                    else if(msg == "Update")
                    {
                        lead = entity.GetAttributeValue<EntityReference>("custom_lead")?.Id ?? Guid.Empty;

                        Entity Task = new Entity("task");
                        Task["subject"] = "A lead product has been updated to this lead, Action need to be taken";
                        Task["regardingobjectid"] = new EntityReference("custom_lead", lead);
                        service.Update(Task);
                    }
                    
                    
                    
                    

                }

                catch (Exception ex)
                {
                    tracingService.Trace("Async_Task: {0}", ex.ToString());
                    throw;
                }
            }


        }
    }
}
