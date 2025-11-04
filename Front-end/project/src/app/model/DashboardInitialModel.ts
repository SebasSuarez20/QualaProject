export interface dashboardinitial{
     TotalBranch:number,
}


export interface dashboardMoneyInitial{
     Name:string;
     Symbol:string,
     Id:number,
     FullName:string
}

export interface dashInitialModel{
      TRM:string,
      result:[dashboardinitial[],dashboardMoneyInitial[]]
}