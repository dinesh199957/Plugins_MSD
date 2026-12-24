using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Crossrecord_update
{
    public class CrossRecord : IPlugin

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

                try
                {

                    if (entity.Contains("ownerid"))
                    {

                        EntityReference owner = (EntityReference)entity["ownerid"];
                        tracingService.Trace("CrossRecord: OwnerId: {0}", owner.Id.ToString());
                        Guid ownerid = owner.Id;



                        Guid Lead = entity.Id;

                        QueryExpression query = new QueryExpression("custom_leadproduct")

                        {
                            ColumnSet = new ColumnSet("custom_lead"),
                            Criteria = new FilterExpression()
                            {
                                Conditions =
                            {
                            new ConditionExpression("custom_lead", ConditionOperator.Equal, Lead)
                            }
                            }
                        };

                        EntityCollection Leadproducts = service.RetrieveMultiple(query);

                        // The new owner: a systemuser or team reference
                        EntityReference newOwner = new EntityReference("systemuser", ownerid);

                        if (Leadproducts.Entities.Count > 0)
                        {
                            var batch = new ExecuteMultipleRequest
                            {
                                Settings = new ExecuteMultipleSettings
                                {
                                    ContinueOnError = false,
                                    ReturnResponses = false
                                },
                                Requests = new OrganizationRequestCollection()
                            };

                            foreach (Entity leadProduct in Leadproducts.Entities)
                            {
                                Entity update = new Entity("custom_leadproduct", leadProduct.Id);
                                update["ownerid"] = newOwner;

                                batch.Requests.Add(new UpdateRequest { Target = update });
                            }

                            ExecuteMultipleResponse response = (ExecuteMultipleResponse)service.Execute(batch);

                            if (response.IsFaulted)
                            {
                                throw new InvalidPluginExecutionException("Failed to update the owner of one or more lead products.");
                            }

                        }
                    }
                }









                catch (Exception ex)
                {
                    tracingService.Trace("CrossRecord: {0}", ex.ToString());
                    throw;

                }
            }
        }

    }

}

