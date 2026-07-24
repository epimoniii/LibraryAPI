# LibraryAPI

The project has been split up into 3 main parts
	- Domain folder, where all the EF core and it's repositories live
	- API folder, where the controllers and DTO's are stored
	- Services folder, where all the connecting services that connect the two layers live

I wanted to make the layers especially separated, with the thought, that if either the API, or Domain folder is placed into another project,
All the code functionality will still be valid.

The domain folder contains some seed data for the in-memory database. I stayed with the in-memory variant, so the project does not need extra setup to try out.

Services and repositories has been dependency injected with interfaces, to facilitate easy mocking and testing.
All the services and repositories has been scope injected, so that every API request is truly separate and cannot affect/depend on eachother.

I picked the AutoMapper plugin for the simple DTO interchanges, more complex mappings (especially mapping up to a higher object) has been done by hand.

The service and repositories contain a very simplified error handling with either null checking, or a Task<bool> return.

API testing was done by hand through the swagger frontend.

Extra documentation strings are missing above the functions, because standing with the OOP self describing role, the project is small enough that the code is easily understood.
