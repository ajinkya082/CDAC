package Practise.Maps;

public class FindDistinctElement {
	public static int distinct(int arr[],int arr2[]) {
		int count=0;
		for(int i=0;i<arr.length;i++) {
			for(int j=0;j<arr.length;j++) {
				if(arr2[j]==arr[i]) {
					continue;
				}
				else {
					arr2[j]=arr[i];
					count++;
				}
			}
		}
		return count;
	}
	public static void main(String[] args) {
		// TODO Auto-generated method stub
		int arr[]= {2,2,3,2};
		int arr2[]=new int[arr.length];
		System.out.println(distinct(arr, arr2));
	}

}
