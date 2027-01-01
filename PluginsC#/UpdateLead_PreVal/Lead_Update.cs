using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UpdateLead_PreVal
{
    public class Lead_Update : IPlugin

    {
        public void Execute(IServiceProvider serviceProvider)
        { // Obtain the tracing service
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

                Entity PreImg = context.PreEntityImages["PreImg"];

                int depth = context.Depth;
                tracingService.Trace($"depth : {depth}");

                int FS_budget = 0;
                
                int FS_Email = 0;
                int FS_phone = 0;
                int FS_Lnkd_AorC = 0;
                EntityReference linkedAorC = null;

                try

                {
                    

                    if (entity.Contains("custom_mailid"))
                    {
                        FS_Email = 20;
                    }
                    else if(PreImg.Contains("custom_mailid"))
                    {
                        FS_Email = 20;
                    }

                    if (entity.Contains("custom_phone"))
                    {
                        FS_phone = 20;
                    }
                    else if(PreImg.Contains("custom_phone"))


                    {
                        FS_phone = 20;

                    }

                    if (entity.Contains("custom_totalproductvalue"))
                    {
                        FS_budget = 10;
                    }
                    else if (PreImg.Contains("custom_totalproductvalue"))


                    {
                        FS_budget = 10;

                    }

                    if (entity.Contains("custom_totalproductvalue") && entity.GetAttributeValue<Money>("custom_totalproductvalue") != null)


                    {
                        var totalProductValue = entity.GetAttributeValue<Money>("custom_totalproductvalue").Value;
                        if (totalProductValue > 100000)
                        {
                            FS_budget = 20;
                        }

                    }

                    else if(PreImg.Contains("custom_totalproductvalue") && PreImg.GetAttributeValue<Money>("custom_totalproductvalue") != null)
                    {

                        var totalProductValue = PreImg.GetAttributeValue<Money>("custom_totalproductvalue").Value;
                        if (totalProductValue > 100000)
                        {
                            FS_budget = 20;
                        }
                    }


                    if(entity.Contains("custom_linkedaccorcontact"))
 

                    { 
                        
                         linkedAorC = entity.GetAttributeValue<EntityReference>("custom_linkedaccorcontact");
                    }

                    else if (PreImg.Contains("custom_linkedaccorcontact"))

                    {
                         linkedAorC = PreImg.GetAttributeValue<EntityReference>("custom_linkedaccorcontact");

                    }
                    string lnkedent = null;
                    if (linkedAorC != null)
                    {
                        lnkedent = linkedAorC.LogicalName;


                        if (lnkedent == "account")
                        {
                            FS_Lnkd_AorC = 20;
                        }

                        else if (lnkedent == "contact")

                        {
                            FS_Lnkd_AorC = 10;
                        }
                    }


                    var LeadScore = FS_budget + FS_Email + FS_phone + FS_Lnkd_AorC;
                    Console.WriteLine($"lead score is {LeadScore}");

                    if (LeadScore >= 50)
                    {
                        entity["custom_leadscore"] = LeadScore;
                    }

                    else throw new InvalidPluginExecutionException("Lead score is less than 50, cannot create lead.");

                }

                catch
                {
                    throw new InvalidPluginExecutionException("catched");
                }



            }

          
        }
    }
}
